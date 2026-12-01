using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using System.Globalization;
using System.Security.Claims;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using MongoDB.Driver.GridFS;

var builder = WebApplication.CreateBuilder(args);
const long maximumVideoSizeBytes = 500L * 1024 * 1024;
builder.WebHost.ConfigureKestrel(options =>
    options.Limits.MaxRequestBodySize = maximumVideoSizeBytes + 1024 * 1024);
builder.Services.Configure<FormOptions>(options =>
    options.MultipartBodyLengthLimit = maximumVideoSizeBytes + 1024 * 1024);
builder.Services.AddAuthentication("Bearer")
    .AddScheme<AuthenticationSchemeOptions, BearerTokenHandler>("Bearer", _ => { });
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.AddPolicy("SchoolAdministrators", policy =>
        policy.RequireRole("SuperAdmin", "Principal"));
});
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IHrmsService, HrmsService>();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

var mongoSettings = builder.Configuration.GetSection("Mongo").Get<MongoSettings>() ?? new MongoSettings();
if (string.IsNullOrWhiteSpace(mongoSettings.ConnectionString))
{
    throw new InvalidOperationException(
        "MongoDB connection string is missing. Configure Mongo:ConnectionString with .NET user-secrets or the Mongo__ConnectionString environment variable.");
}

MongoUrl.Create(mongoSettings.ConnectionString);

builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("Mongo"));
builder.Services.AddSingleton<IMongoClient>(services =>
{
    return new MongoClient(mongoSettings.ConnectionString);
});
builder.Services.AddSingleton(services =>
{
    return services.GetRequiredService<IMongoClient>().GetDatabase(mongoSettings.DatabaseName);
});
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
if (builder.Environment.IsDevelopment())
{
    allowedOrigins = [.. allowedOrigins, "http://localhost:5173", "http://localhost:8081"];
}
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(allowedOrigins.Distinct(StringComparer.OrdinalIgnoreCase).ToArray())
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();
var database = app.Services.GetRequiredService<IMongoDatabase>();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors();
var webRootPath = app.Environment.WebRootPath;
if (webRootPath is not null && File.Exists(Path.Combine(webRootPath, "index.html")))
{
    app.UseDefaultFiles();
    app.UseStaticFiles();
}
app.UseAuthentication();
app.UseAuthorization();
app.MapOpenApi().AllowAnonymous();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", service = "School ERP API" }))
    .AllowAnonymous();
app.MapAuthEndpoints();
app.MapHrmsEndpoints();
app.MapQuizEndpoints();

var bootstrapUsername = builder.Configuration["BootstrapAdmin:Username"];
var bootstrapPassword = builder.Configuration["BootstrapAdmin:Password"];
var accounts = database.GetCollection<AuthAccount>("accounts");
await accounts.Indexes.CreateOneAsync(
    new CreateIndexModel<AuthAccount>(
        Builders<AuthAccount>.IndexKeys.Ascending(account => account.NormalizedUsername),
        new CreateIndexOptions { Unique = true }));
await database.GetCollection<AuthSession>("authSessions").Indexes.CreateOneAsync(
    new CreateIndexModel<AuthSession>(
        Builders<AuthSession>.IndexKeys.Ascending(session => session.ExpiresAtUtc),
        new CreateIndexOptions { ExpireAfter = TimeSpan.Zero }));
await database.GetCollection<TeacherAttendance>("teacherAttendance").Indexes.CreateOneAsync(
    new CreateIndexModel<TeacherAttendance>(
        Builders<TeacherAttendance>.IndexKeys
            .Ascending(item => item.AccountId)
            .Ascending(item => item.Date),
        new CreateIndexOptions { Unique = true }));
await database.GetCollection<LmsQuizAttempt>("lmsQuizAttempts").Indexes.CreateOneAsync(
    new CreateIndexModel<LmsQuizAttempt>(
        Builders<LmsQuizAttempt>.IndexKeys
            .Ascending(item => item.QuizRecordId)
            .Ascending(item => item.StudentAccountId)
            .Descending(item => item.SubmittedAtUtc)));
if (app.Environment.IsProduction() &&
    (string.IsNullOrWhiteSpace(bootstrapUsername) ||
     string.IsNullOrWhiteSpace(bootstrapPassword) ||
     !AccountService.IsValidPassword(bootstrapPassword)))
{
    throw new InvalidOperationException(
        "Production requires BootstrapAdmin:Username and a BootstrapAdmin:Password of at least 12 characters with letters and numbers.");
}

if (!string.IsNullOrWhiteSpace(bootstrapUsername) && !string.IsNullOrWhiteSpace(bootstrapPassword))
{
    if (!AccountService.IsValidPassword(bootstrapPassword))
    {
        throw new InvalidOperationException(
            "BootstrapAdmin:Password must be at least 12 characters and contain letters and numbers.");
    }

    await app.Services.GetRequiredService<IAccountService>()
        .EnsureBootstrapAdminAsync(bootstrapUsername, bootstrapPassword, CancellationToken.None);
}

app.MapPost("/api/admission-enquiries", async (AdmissionEnquiryRequest request, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.ParentName) ||
        string.IsNullOrWhiteSpace(request.StudentName) ||
        string.IsNullOrWhiteSpace(request.Email) ||
        string.IsNullOrWhiteSpace(request.Phone) ||
        string.IsNullOrWhiteSpace(request.Grade))
    {
        return Results.BadRequest(new { message = "Please provide all required admission enquiry details." });
    }

    var enquiry = new AdmissionEnquiry
    {
        ParentName = request.ParentName.Trim(),
        StudentName = request.StudentName.Trim(),
        Email = request.Email.Trim(),
        Phone = request.Phone.Trim(),
        Grade = request.Grade.Trim(),
        Status = "New",
        CreatedAtUtc = DateTime.UtcNow
    };

    await database.GetCollection<AdmissionEnquiry>("admissionEnquiries")
        .InsertOneAsync(enquiry, cancellationToken: cancellationToken);

    return Results.Created($"/api/admission-enquiries/{enquiry.Id}", new { enquiry.Id, enquiry.Status });
}).AllowAnonymous();

app.MapGet("/api/students", async (string? search, ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    if (!IsSchoolAdministrator(user))
    {
        return Results.Forbid();
    }

    var collection = database.GetCollection<Student>("students");
    var filter = string.IsNullOrWhiteSpace(search)
        ? Builders<Student>.Filter.Empty
        : Builders<Student>.Filter.Regex(student => student.FullName, new BsonRegularExpression(search.Trim(), "i"));
    var students = await collection.Find(filter).Limit(100).ToListAsync(cancellationToken);
    return Results.Ok(students);
});

app.MapGet("/api/erp/{moduleId}/records", async (string moduleId, ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    if (!IsValidModuleId(moduleId))
    {
        return Results.BadRequest(new { message = "A valid module ID is required." });
    }

    var isAdministrator = IsSchoolAdministrator(user);
    var role = user.FindFirstValue(ClaimTypes.Role);
    if (!isAdministrator &&
        (role is not ("Teacher" or "Student") || !moduleId.StartsWith("lms-", StringComparison.Ordinal)))
    {
        return Results.Forbid();
    }

    var filter = Builders<ErpRecord>.Filter.Eq(record => record.ModuleId, moduleId);
    var records = await database.GetCollection<ErpRecord>("erpRecords")
        .Find(filter)
        .SortByDescending(record => record.UpdatedAtUtc)
        .Limit(200)
        .ToListAsync(cancellationToken);

    if ((role is "Student" or "Teacher") && !isAdministrator)
    {
        var grade = user.FindFirstValue("grade");
        var section = user.FindFirstValue("section");
        records = records.Where(record =>
            FieldMatches(record, "grade", grade) &&
            FieldMatches(record, "section", section)).ToList();
    }
    if (role == "Student" && moduleId == "lms-quizzes")
    {
        foreach (var record in records)
        {
            var answerKey = record.Fields.Keys.FirstOrDefault(
                key => key.Equals("correctOption", StringComparison.OrdinalIgnoreCase));
            if (answerKey is not null)
            {
                record.Fields.Remove(answerKey);
            }
        }
    }

    return Results.Ok(records);
});

app.MapPost("/api/erp/{moduleId}/records", async (string moduleId, SaveErpRecordRequest request, ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    if (!CanManageLmsRecords(user, moduleId))
    {
        return Results.Forbid();
    }

    if (!IsValidModuleId(moduleId) || !IsValidRecord(request.Title, request.Fields))
    {
        return Results.BadRequest(new { message = "Provide a title and no more than 30 fields (each up to 2,000 characters)." });
    }

    var record = new ErpRecord
    {
        ModuleId = moduleId,
        Title = request.Title.Trim(),
        Status = NormalizeStatus(request.Status),
        Fields = NormalizeFields(request.Fields),
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow
    };
    if (!CanManageRecordForClass(user, record))
    {
        return Results.Forbid();
    }

    await database.GetCollection<ErpRecord>("erpRecords")
        .InsertOneAsync(record, cancellationToken: cancellationToken);

    return Results.Created($"/api/erp/{moduleId}/records/{record.Id}", record);
});

app.MapPut("/api/erp/{moduleId}/records/{id}", async (string moduleId, string id, SaveErpRecordRequest request, ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    if (!CanManageLmsRecords(user, moduleId))
    {
        return Results.Forbid();
    }

    if (!IsValidModuleId(moduleId) || !ObjectId.TryParse(id, out _) || !IsValidRecord(request.Title, request.Fields))
    {
        return Results.BadRequest(new { message = "Provide a valid record ID, title, and up to 30 fields (each up to 2,000 characters)." });
    }

    var records = database.GetCollection<ErpRecord>("erpRecords");
    var filter = Builders<ErpRecord>.Filter.And(
        Builders<ErpRecord>.Filter.Eq(record => record.Id, id),
        Builders<ErpRecord>.Filter.Eq(record => record.ModuleId, moduleId));
    var existing = await records.Find(filter).FirstOrDefaultAsync(cancellationToken);
    if (existing is null)
    {
        return Results.NotFound(new { message = "Record not found." });
    }

    if (!CanManageRecordForClass(user, existing))
    {
        return Results.Forbid();
    }

    var updatedRecord = new ErpRecord
    {
        Id = existing.Id,
        ModuleId = existing.ModuleId,
        Title = request.Title.Trim(),
        Status = NormalizeStatus(request.Status),
        Fields = NormalizeFields(request.Fields),
        CreatedAtUtc = existing.CreatedAtUtc,
        UpdatedAtUtc = DateTime.UtcNow
    };
    if (!CanManageRecordForClass(user, updatedRecord))
    {
        return Results.Forbid();
    }

    await records.ReplaceOneAsync(filter, updatedRecord, cancellationToken: cancellationToken);

    return Results.Ok(updatedRecord);
});

app.MapDelete("/api/erp/{moduleId}/records/{id}", async (string moduleId, string id, ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    if (!CanManageLmsRecords(user, moduleId))
    {
        return Results.Forbid();
    }

    if (!IsValidModuleId(moduleId) || !ObjectId.TryParse(id, out _))
    {
        return Results.BadRequest(new { message = "A valid module ID and record ID are required." });
    }

    var filter = Builders<ErpRecord>.Filter.And(
        Builders<ErpRecord>.Filter.Eq(record => record.Id, id),
        Builders<ErpRecord>.Filter.Eq(record => record.ModuleId, moduleId));
    var records = database.GetCollection<ErpRecord>("erpRecords");
    var existing = await records.Find(filter).FirstOrDefaultAsync(cancellationToken);
    if (existing is null)
    {
        return Results.NotFound();
    }
    if (!CanManageRecordForClass(user, existing))
    {
        return Results.Forbid();
    }
    var result = await records.DeleteOneAsync(filter, cancellationToken);

    return result.DeletedCount == 0 ? Results.NotFound() : Results.NoContent();
});

app.MapGet("/api/lms/timetables", async (string academicYear, ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    if (!IsSchoolAdministrator(user) && !user.IsInRole("Teacher") && !user.IsInRole("Student"))
    {
        return Results.Forbid();
    }
    if (string.IsNullOrWhiteSpace(academicYear))
    {
        return Results.BadRequest(new { message = "An academic year is required." });
    }

    var timetable = await database.GetCollection<GeneratedTimetableDocument>("generatedTimetables")
        .Find(record => record.AcademicYear == academicYear.Trim())
        .FirstOrDefaultAsync(cancellationToken);
    return Results.Ok(new { timetable });
});

app.MapPost("/api/lms/timetables/generate", async (
    GenerateTimetableRequest request,
    ClaimsPrincipal user,
    IMongoDatabase database,
    CancellationToken cancellationToken) =>
{
    if (!IsSchoolAdministrator(user))
    {
        return Results.Forbid();
    }

    var records = database.GetCollection<ErpRecord>("erpRecords");
    var mappings = await records.Find(record => record.ModuleId == "teacher-subject-mapping")
        .Limit(5000)
        .ToListAsync(cancellationToken);
    var availability = await records.Find(record => record.ModuleId == "teacher-availability")
        .Limit(5000)
        .ToListAsync(cancellationToken);
    var result = GenerateTimetable(request, mappings, availability);
    if (!result.Succeeded || result.Timetable is null)
    {
        return Results.BadRequest(new { message = result.Error ?? "Unable to generate a timetable." });
    }

    var timetables = database.GetCollection<GeneratedTimetableDocument>("generatedTimetables");
    var timetable = result.Timetable;
    var filter = Builders<GeneratedTimetableDocument>.Filter.Eq(record => record.AcademicYear, timetable.AcademicYear);
    var existing = await timetables.Find(filter).FirstOrDefaultAsync(cancellationToken);
    timetable.Id = existing?.Id;
    await timetables.ReplaceOneAsync(
        filter,
        timetable,
        new ReplaceOptions { IsUpsert = true },
        cancellationToken);

    return Results.Ok(timetable);
});

app.MapGet("/api/lms/recorded-lessons", async (ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    if (!IsSchoolAdministrator(user) && !user.IsInRole("Teacher") && !user.IsInRole("Student"))
    {
        return Results.Forbid();
    }
    var files = await database.GetCollection<BsonDocument>("recordedLessons.files")
        .Find(FilterDefinition<BsonDocument>.Empty)
        .Sort(Builders<BsonDocument>.Sort.Descending("uploadDate"))
        .Limit(100)
        .ToListAsync(cancellationToken);

    var lessons = files.Select(file => new
    {
        Id = file.GetValue("_id").ToString(),
        Title = ReadMetadata(file, "title"),
        Grade = ReadMetadata(file, "grade"),
        Section = ReadMetadata(file, "section"),
        Subject = ReadMetadata(file, "subject"),
        Teacher = ReadMetadata(file, "teacher"),
        ContentType = ReadMetadata(file, "contentType"),
        Size = file.GetValue("length", 0).ToInt64(),
        UploadedAtUtc = file.GetValue("uploadDate", BsonNull.Value).ToString()
    });
    if ((user.IsInRole("Student") || user.IsInRole("Teacher")) && !IsSchoolAdministrator(user))
    {
        var grade = user.FindFirstValue("grade");
        var section = user.FindFirstValue("section");
        lessons = lessons.Where(lesson =>
            string.Equals(lesson.Grade, grade, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(lesson.Section, section, StringComparison.OrdinalIgnoreCase));
    }

    return Results.Ok(lessons);
});

app.MapPost("/api/lms/recorded-lessons", async (
    [Microsoft.AspNetCore.Mvc.FromForm] string title,
    [Microsoft.AspNetCore.Mvc.FromForm] string grade,
    [Microsoft.AspNetCore.Mvc.FromForm] string section,
    [Microsoft.AspNetCore.Mvc.FromForm] string subject,
    [Microsoft.AspNetCore.Mvc.FromForm] string? teacher,
    [Microsoft.AspNetCore.Mvc.FromForm] string? description,
    [Microsoft.AspNetCore.Mvc.FromForm] IFormFile video,
    ClaimsPrincipal user,
    IMongoDatabase database,
    CancellationToken cancellationToken) =>
{
    if (!IsSchoolAdministrator(user) && !user.IsInRole("Teacher"))
    {
        return Results.Forbid();
    }

    if (string.IsNullOrWhiteSpace(title) ||
        string.IsNullOrWhiteSpace(grade) ||
        string.IsNullOrWhiteSpace(section) ||
        string.IsNullOrWhiteSpace(subject) ||
        video is null ||
        video.Length == 0)
    {
        return Results.BadRequest(new { message = "Title, grade, section, subject, and a video file are required." });
    }

    if (user.IsInRole("Teacher") &&
        (!string.Equals(grade.Trim(), user.FindFirstValue("grade"), StringComparison.OrdinalIgnoreCase) ||
         !string.Equals(section.Trim(), user.FindFirstValue("section"), StringComparison.OrdinalIgnoreCase)))
    {
        return Results.Forbid();
    }

    if (video.Length > maximumVideoSizeBytes)
    {
        return Results.BadRequest(new { message = "The maximum recorded lesson size is 500 MB." });
    }

    var extension = Path.GetExtension(video.FileName).ToLowerInvariant();
    if (extension is not (".mp4" or ".webm" or ".mov" or ".m4v"))
    {
        return Results.BadRequest(new { message = "Upload an MP4, WebM, MOV, or M4V video." });
    }

    var bucket = new GridFSBucket(database, new GridFSBucketOptions { BucketName = "recordedLessons" });
    var metadata = new BsonDocument
    {
        { "title", title.Trim() },
        { "grade", grade.Trim() },
        { "section", section.Trim() },
        { "subject", subject.Trim() },
        { "teacher", user.FindFirstValue("displayName") ?? teacher?.Trim() ?? string.Empty },
        { "description", description?.Trim() ?? string.Empty },
        { "uploadedByAccountId", user.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty },
        { "contentType", GetVideoContentType(extension) },
        { "uploadedAtUtc", DateTime.UtcNow }
    };

    await using var input = video.OpenReadStream();
    var id = await bucket.UploadFromStreamAsync(
        $"{Guid.NewGuid():N}{extension}",
        input,
        new GridFSUploadOptions { Metadata = metadata },
        cancellationToken);

    return Results.Created($"/api/lms/recorded-lessons/{id}/video", new { id = id.ToString(), title = title.Trim() });
}).DisableAntiforgery();

app.MapGet("/api/lms/recorded-lessons/{id}/video", async (string id, ClaimsPrincipal user, IMongoDatabase database, HttpContext httpContext, CancellationToken cancellationToken) =>
{
    if (!IsSchoolAdministrator(user) && !user.IsInRole("Teacher") && !user.IsInRole("Student"))
    {
        return Results.Forbid();
    }
    if (!ObjectId.TryParse(id, out var objectId))
    {
        return Results.BadRequest(new { message = "A valid recorded lesson ID is required." });
    }

    var bucket = new GridFSBucket(database, new GridFSBucketOptions { BucketName = "recordedLessons" });
    GridFSDownloadStream video;
    try
    {
        video = await bucket.OpenDownloadStreamAsync(objectId, cancellationToken: cancellationToken);
    }
    catch (GridFSFileNotFoundException)
    {
        return Results.NotFound(new { message = "Recorded lesson not found." });
    }

    if ((user.IsInRole("Student") || user.IsInRole("Teacher")) && !IsSchoolAdministrator(user))
    {
        var grade = ReadMetadata(video.FileInfo.Metadata ?? new BsonDocument(), "grade");
        var section = ReadMetadata(video.FileInfo.Metadata ?? new BsonDocument(), "section");
        if (!string.Equals(grade, user.FindFirstValue("grade"), StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(section, user.FindFirstValue("section"), StringComparison.OrdinalIgnoreCase))
        {
            await video.DisposeAsync();
            return Results.Forbid();
        }
    }

    httpContext.Response.Headers.CacheControl = "no-store, private";
    return Results.Stream(video, video.FileInfo.Metadata?["contentType"].AsString ?? "video/mp4");
});

app.MapDelete("/api/lms/recorded-lessons/{id}", async (string id, ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    if (!IsSchoolAdministrator(user) && !user.IsInRole("Teacher"))
    {
        return Results.Forbid();
    }

    if (!ObjectId.TryParse(id, out var objectId))
    {
        return Results.BadRequest(new { message = "A valid recorded lesson ID is required." });
    }

    var file = await database.GetCollection<BsonDocument>("recordedLessons.files")
        .Find(Builders<BsonDocument>.Filter.Eq("_id", objectId))
        .FirstOrDefaultAsync(cancellationToken);
    if (file is null)
    {
        return Results.NotFound(new { message = "Recorded lesson not found." });
    }
    if (user.IsInRole("Teacher") && !IsSchoolAdministrator(user) &&
        ReadMetadata(file, "uploadedByAccountId") != user.FindFirstValue(ClaimTypes.NameIdentifier))
    {
        return Results.Forbid();
    }

    var bucket = new GridFSBucket(database, new GridFSBucketOptions { BucketName = "recordedLessons" });
    try
    {
        await bucket.DeleteAsync(objectId, cancellationToken);
        return Results.NoContent();
    }
    catch (GridFSFileNotFoundException)
    {
        return Results.NotFound(new { message = "Recorded lesson not found." });
    }
});

app.MapPost("/api/students", async (CreateStudentRequest request, ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    if (!IsSchoolAdministrator(user))
    {
        return Results.Forbid();
    }

    if (string.IsNullOrWhiteSpace(request.FullName) ||
        string.IsNullOrWhiteSpace(request.StudentNumber) ||
        string.IsNullOrWhiteSpace(request.Grade) ||
        string.IsNullOrWhiteSpace(request.Section))
    {
        return Results.BadRequest(new { message = "Name, student number, grade, and section are required." });
    }

    var students = database.GetCollection<Student>("students");
    var duplicate = await students.Find(student => student.StudentNumber == request.StudentNumber.Trim())
        .AnyAsync(cancellationToken);
    if (duplicate)
    {
        return Results.Conflict(new { message = "A student with this student number already exists." });
    }

    var student = new Student
    {
        FullName = request.FullName.Trim(),
        StudentNumber = request.StudentNumber.Trim(),
        Grade = request.Grade.Trim(),
        Section = request.Section.Trim(),
        CreatedAtUtc = DateTime.UtcNow
    };
    await students.InsertOneAsync(student, cancellationToken: cancellationToken);

    return Results.Created($"/api/students/{student.Id}", student);
});

if (webRootPath is not null && File.Exists(Path.Combine(webRootPath, "index.html")))
{
    app.MapFallback(async (HttpContext context) =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.SendFileAsync(Path.Combine(webRootPath, "index.html"), context.RequestAborted);
    }).AllowAnonymous();
}

app.Run();

static bool IsValidModuleId(string moduleId) =>
    !string.IsNullOrWhiteSpace(moduleId) &&
    moduleId.Length <= 80 &&
    moduleId.All(character => char.IsAsciiLetterOrDigit(character) || character == '-');

static bool IsSchoolAdministrator(ClaimsPrincipal user) =>
    user.IsInRole("SuperAdmin") || user.IsInRole("Principal");

static bool CanManageLmsRecords(ClaimsPrincipal user, string moduleId) =>
    IsSchoolAdministrator(user) ||
    (user.IsInRole("Teacher") &&
     moduleId.StartsWith("lms-", StringComparison.Ordinal) &&
     moduleId is "lms-notes" or "lms-homework" or "lms-papers" or "lms-quizzes");

static bool CanManageRecordForClass(ClaimsPrincipal user, ErpRecord record) =>
    IsSchoolAdministrator(user) ||
    (user.IsInRole("Teacher") &&
     FieldMatches(record, "grade", user.FindFirstValue("grade")) &&
     FieldMatches(record, "section", user.FindFirstValue("section")));

static bool FieldMatches(ErpRecord record, string name, string? expected) =>
    !string.IsNullOrWhiteSpace(expected) &&
    record.Fields.TryGetValue(name, out var value) &&
    string.Equals(value, expected, StringComparison.OrdinalIgnoreCase);

static bool IsValidRecord(string title, Dictionary<string, string>? fields) =>
    !string.IsNullOrWhiteSpace(title) &&
    title.Trim().Length <= 150 &&
    fields is { Count: <= 30 } &&
    fields.All(field => field.Key.Length <= 80 && field.Value.Length <= 2000);

static Dictionary<string, string> NormalizeFields(Dictionary<string, string> fields) =>
    fields.ToDictionary(field => field.Key.Trim(), field => field.Value.Trim(), StringComparer.OrdinalIgnoreCase);

static string NormalizeStatus(string? status) =>
    string.IsNullOrWhiteSpace(status) ? "Active" : status.Trim()[..Math.Min(status.Trim().Length, 40)];

static TimetableGenerationResult GenerateTimetable(
    GenerateTimetableRequest request,
    IReadOnlyCollection<ErpRecord> mappings,
    IReadOnlyCollection<ErpRecord> availabilityRecords)
{
    if (string.IsNullOrWhiteSpace(request.AcademicYear))
    {
        return TimetableGenerationResult.Failure("Select an academic year.");
    }

    var days = request.SchoolDays?
        .Where(day => !string.IsNullOrWhiteSpace(day))
        .Select(day => day.Trim())
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList() ?? [];
    if (days.Count == 0 || days.Any(day => !Enum.TryParse<DayOfWeek>(day, true, out _)))
    {
        return TimetableGenerationResult.Failure("Select one or more valid school days.");
    }

    if (request.PeriodsPerDay is < 1 or > 12)
    {
        return TimetableGenerationResult.Failure("Periods per day must be between 1 and 12.");
    }

    if (request.PeriodLengthMinutes is < 20 or > 120)
    {
        return TimetableGenerationResult.Failure("Period length must be between 20 and 120 minutes.");
    }

    if (!TimeOnly.TryParseExact(request.SchoolStartTime, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var schoolStart) ||
        !TimeOnly.TryParseExact(request.LunchStartTime, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var lunchStart) ||
        !TimeOnly.TryParseExact(request.LunchEndTime, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var lunchEnd) ||
        lunchEnd <= lunchStart)
    {
        return TimetableGenerationResult.Failure("Enter valid 24-hour start and lunch times.");
    }

    var schoolEndMinutes = schoolStart.ToTimeSpan().TotalMinutes + request.PeriodsPerDay * request.PeriodLengthMinutes;
    if (schoolEndMinutes >= 24 * 60)
    {
        return TimetableGenerationResult.Failure("Teaching periods must finish before midnight.");
    }

    var schoolEnd = schoolStart.AddMinutes(request.PeriodsPerDay * request.PeriodLengthMinutes);
    if (schoolEnd > lunchStart)
    {
        return TimetableGenerationResult.Failure("Teaching periods overlap the fixed lunch break. Adjust the school start time or lunch time.");
    }

    var classAssignments = new Dictionary<string, ClassPlan>(StringComparer.OrdinalIgnoreCase);
    foreach (var mapping in mappings.Where(record =>
                 record.Status.Equals("Active", StringComparison.OrdinalIgnoreCase) ||
                 string.IsNullOrWhiteSpace(record.Status)))
    {
        var academicYear = ReadErpField(mapping, "academicYear");
        if (!string.IsNullOrWhiteSpace(academicYear) &&
            !academicYear.Equals(request.AcademicYear.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            continue;
        }

        var grade = ReadErpField(mapping, "grade");
        var section = ReadErpField(mapping, "section");
        var subject = ReadErpField(mapping, "subject");
        var teacher = ReadErpField(mapping, "teacher");
        var periodsText = ReadErpField(mapping, "periodsPerWeek");
        if (string.IsNullOrWhiteSpace(grade) ||
            string.IsNullOrWhiteSpace(section) ||
            string.IsNullOrWhiteSpace(subject) ||
            string.IsNullOrWhiteSpace(teacher))
        {
            continue;
        }

        if (!int.TryParse(periodsText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var periods) || periods < 1)
        {
            return TimetableGenerationResult.Failure(
                $"Teacher-subject mapping for {grade}-{section} / {subject} needs a positive periods-per-week value.");
        }

        var classKey = $"{grade.Trim()}|{section.Trim()}";
        if (!classAssignments.TryGetValue(classKey, out var plan))
        {
            plan = new ClassPlan(grade.Trim(), section.Trim());
            classAssignments.Add(classKey, plan);
        }

        var existing = plan.Assignments.FirstOrDefault(assignment =>
            assignment.Subject.Equals(subject.Trim(), StringComparison.OrdinalIgnoreCase) &&
            assignment.Teacher.Equals(teacher.Trim(), StringComparison.OrdinalIgnoreCase));
        if (existing is null)
        {
            plan.Assignments.Add(new SubjectAssignment(subject.Trim(), teacher.Trim(), periods));
        }
        else
        {
            existing.PeriodsPerWeek += periods;
            existing.Remaining += periods;
        }
    }

    if (classAssignments.Count == 0)
    {
        return TimetableGenerationResult.Failure(
            "No active teacher-subject mappings were found for this academic year. Add mappings with teacher, subject, grade, section, and periods per week first.");
    }

    var requiredPeriods = days.Count * request.PeriodsPerDay;
    foreach (var plan in classAssignments.Values)
    {
        var totalPeriods = plan.Assignments.Sum(assignment => assignment.PeriodsPerWeek);
        if (totalPeriods != requiredPeriods)
        {
            return TimetableGenerationResult.Failure(
                $"{plan.Grade}-{plan.Section} has {totalPeriods} mapped periods per week; exactly {requiredPeriods} are required for {days.Count} days × {request.PeriodsPerDay} periods.");
        }
    }

    var plans = classAssignments.Values
        .OrderBy(plan => plan.Grade, StringComparer.OrdinalIgnoreCase)
        .ThenBy(plan => plan.Section, StringComparer.OrdinalIgnoreCase)
        .ToList();
    foreach (var plan in plans)
    {
        plan.Slots = new SubjectAssignment?[requiredPeriods];
    }

    var unavailableSlots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    var daySet = new HashSet<string>(days, StringComparer.OrdinalIgnoreCase);
    foreach (var record in availabilityRecords)
    {
        var availabilityYear = ReadErpField(record, "academicYear");
        if (!string.IsNullOrWhiteSpace(availabilityYear) &&
            !availabilityYear.Equals(request.AcademicYear.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            continue;
        }

        var availability = ReadErpField(record, "availability");
        if (string.IsNullOrWhiteSpace(availability) ||
            availability.Equals("Available", StringComparison.OrdinalIgnoreCase) ||
            availability.Equals("Yes", StringComparison.OrdinalIgnoreCase) ||
            availability.Equals("Active", StringComparison.OrdinalIgnoreCase))
        {
            continue;
        }

        if (!availability.Equals("Not available", StringComparison.OrdinalIgnoreCase) &&
            !availability.Equals("Unavailable", StringComparison.OrdinalIgnoreCase) &&
            !availability.Equals("No", StringComparison.OrdinalIgnoreCase) &&
            !availability.Equals("False", StringComparison.OrdinalIgnoreCase))
        {
            continue;
        }

        var teacher = ReadErpField(record, "teacher");
        var day = ReadErpField(record, "day");
        var periodText = new string(ReadErpField(record, "period").Where(char.IsDigit).ToArray());
        if (!string.IsNullOrWhiteSpace(teacher) &&
            daySet.Contains(day) &&
            int.TryParse(periodText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var period) &&
            period >= 1 && period <= request.PeriodsPerDay)
        {
            unavailableSlots.Add(GetTeacherSlotKey(teacher, day, period));
        }
    }

    var allSlots = plans.Sum(plan => days.Count * request.PeriodsPerDay);
    var teacherSlots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    var searchNodes = 0;
    var searchLimitReached = false;

    bool Search(int assignedCount)
    {
        if (assignedCount == allSlots)
        {
            return true;
        }

        if (++searchNodes > 500_000)
        {
            searchLimitReached = true;
            return false;
        }

        ClassPlan? selectedPlan = null;
        var selectedSlot = -1;
        List<SubjectAssignment>? selectedOptions = null;
        var selectedOptionCount = int.MaxValue;
        foreach (var plan in plans)
        {
            for (var slotIndex = 0; slotIndex < plan.Slots.Length; slotIndex++)
            {
                if (plan.Slots[slotIndex] is not null)
                {
                    continue;
                }

                var day = days[slotIndex / request.PeriodsPerDay];
                var period = slotIndex % request.PeriodsPerDay + 1;
                var optionCount = 0;
                foreach (var assignment in plan.Assignments)
                {
                    if (assignment.Remaining > 0 &&
                        !unavailableSlots.Contains(GetTeacherSlotKey(assignment.Teacher, day, period)) &&
                        !teacherSlots.Contains(GetTeacherSlotKey(assignment.Teacher, day, period)))
                    {
                        optionCount++;
                    }
                }

                if (optionCount == 0)
                {
                    return false;
                }

                if (optionCount < selectedOptionCount)
                {
                    selectedPlan = plan;
                    selectedSlot = slotIndex;
                    selectedOptionCount = optionCount;
                    selectedOptions = plan.Assignments
                        .Where(assignment => assignment.Remaining > 0)
                        .Where(assignment => !unavailableSlots.Contains(GetTeacherSlotKey(assignment.Teacher, day, period)))
                        .Where(assignment => !teacherSlots.Contains(GetTeacherSlotKey(assignment.Teacher, day, period)))
                        .OrderByDescending(assignment => assignment.Remaining)
                        .ToList();
                    if (optionCount == 1)
                    {
                        break;
                    }
                }
            }

            if (selectedOptionCount == 1)
            {
                break;
            }
        }

        if (selectedPlan is null || selectedOptions is null)
        {
            return false;
        }

        var selectedDay = days[selectedSlot / request.PeriodsPerDay];
        var selectedPeriod = selectedSlot % request.PeriodsPerDay + 1;
        foreach (var assignment in selectedOptions)
        {
            var teacherSlotKey = GetTeacherSlotKey(assignment.Teacher, selectedDay, selectedPeriod);
            assignment.Remaining--;
            selectedPlan.Slots[selectedSlot] = assignment;
            teacherSlots.Add(teacherSlotKey);

            if (Search(assignedCount + 1))
            {
                return true;
            }

            selectedPlan.Slots[selectedSlot] = null;
            teacherSlots.Remove(teacherSlotKey);
            assignment.Remaining++;
            if (searchLimitReached)
            {
                return false;
            }
        }

        return false;
    }

    if (!Search(0))
    {
        return TimetableGenerationResult.Failure(
            searchLimitReached
                ? "The timetable search reached its safe limit. Review the teacher mappings and availability, then try again."
                : "No timetable satisfies the teacher availability and no-double-booking rules. Review the mappings and unavailable periods.");
    }

    var generatedClasses = plans.Select(plan => new GeneratedClassTimetable
    {
        Grade = plan.Grade,
        Section = plan.Section,
        Slots = plan.Slots.Select((assignment, index) =>
        {
            var periodIndex = index % request.PeriodsPerDay;
            var start = schoolStart.AddMinutes(periodIndex * request.PeriodLengthMinutes);
            return new GeneratedTimetableSlot
            {
                Day = days[index / request.PeriodsPerDay],
                Period = periodIndex + 1,
                StartTime = start.ToString("HH:mm", CultureInfo.InvariantCulture),
                EndTime = start.AddMinutes(request.PeriodLengthMinutes).ToString("HH:mm", CultureInfo.InvariantCulture),
                Subject = assignment!.Subject,
                Teacher = assignment.Teacher
            };
        }).ToList()
    }).ToList();

    return TimetableGenerationResult.Success(new GeneratedTimetableDocument
    {
        AcademicYear = request.AcademicYear.Trim(),
        SchoolDays = days,
        PeriodsPerDay = request.PeriodsPerDay,
        PeriodLengthMinutes = request.PeriodLengthMinutes,
        SchoolStartTime = request.SchoolStartTime,
        LunchStartTime = request.LunchStartTime,
        LunchEndTime = request.LunchEndTime,
        Classes = generatedClasses,
        GeneratedAtUtc = DateTime.UtcNow
    });
}

static string ReadErpField(ErpRecord record, string name) =>
    record.Fields.FirstOrDefault(field => field.Key.Equals(name, StringComparison.OrdinalIgnoreCase)).Value?.Trim() ?? string.Empty;

static string GetTeacherSlotKey(string teacher, string day, int period) =>
    $"{teacher.Trim().ToUpperInvariant()}|{day.Trim().ToUpperInvariant()}|{period}";

static string ReadMetadata(BsonDocument file, string key)
{
    if (!file.TryGetValue("metadata", out var metadata) ||
        !metadata.IsBsonDocument ||
        !metadata.AsBsonDocument.TryGetValue(key, out var value))
    {
        return string.Empty;
    }

    return value.IsString ? value.AsString : value.ToString() ?? string.Empty;
}

static string GetVideoContentType(string extension) => extension switch
{
    ".webm" => "video/webm",
    ".mov" => "video/quicktime",
    ".m4v" => "video/x-m4v",
    _ => "video/mp4"
};

public sealed class MongoSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = "school_erp";
}

public sealed class AdmissionEnquiry
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public required string ParentName { get; set; }
    public required string StudentName { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public required string Grade { get; set; }
    public required string Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class Student
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public required string FullName { get; set; }
    public required string StudentNumber { get; set; }
    public required string Grade { get; set; }
    public required string Section { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class ErpRecord
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public required string ModuleId { get; set; }
    public required string Title { get; set; }
    public required string Status { get; set; }
    public required Dictionary<string, string> Fields { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

public sealed record AdmissionEnquiryRequest(string ParentName, string StudentName, string Email, string Phone, string Grade);
public sealed record CreateStudentRequest(string FullName, string StudentNumber, string Grade, string Section);
public sealed record SaveErpRecordRequest(string Title, string? Status, Dictionary<string, string> Fields);
public sealed record GenerateTimetableRequest(
    string AcademicYear,
    string[] SchoolDays,
    int PeriodsPerDay,
    int PeriodLengthMinutes,
    string SchoolStartTime,
    string LunchStartTime,
    string LunchEndTime);

public sealed class TimetableGenerationResult
{
    private TimetableGenerationResult(bool succeeded, string? error, GeneratedTimetableDocument? timetable)
    {
        Succeeded = succeeded;
        Error = error;
        Timetable = timetable;
    }

    public bool Succeeded { get; }
    public string? Error { get; }
    public GeneratedTimetableDocument? Timetable { get; }

    public static TimetableGenerationResult Failure(string error) => new(false, error, null);
    public static TimetableGenerationResult Success(GeneratedTimetableDocument timetable) => new(true, null, timetable);
}

public sealed class GeneratedTimetableDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    public required string AcademicYear { get; set; }
    public required List<string> SchoolDays { get; set; }
    public int PeriodsPerDay { get; set; }
    public int PeriodLengthMinutes { get; set; }
    public required string SchoolStartTime { get; set; }
    public required string LunchStartTime { get; set; }
    public required string LunchEndTime { get; set; }
    public required List<GeneratedClassTimetable> Classes { get; set; }
    public DateTime GeneratedAtUtc { get; set; }
}

public sealed class GeneratedClassTimetable
{
    public required string Grade { get; set; }
    public required string Section { get; set; }
    public required List<GeneratedTimetableSlot> Slots { get; set; }
}

public sealed class GeneratedTimetableSlot
{
    public required string Day { get; set; }
    public int Period { get; set; }
    public required string StartTime { get; set; }
    public required string EndTime { get; set; }
    public required string Subject { get; set; }
    public required string Teacher { get; set; }
}

public sealed class ClassPlan
{
    public ClassPlan(string grade, string section)
    {
        Grade = grade;
        Section = section;
    }

    public string Grade { get; }
    public string Section { get; }
    public List<SubjectAssignment> Assignments { get; } = [];
    public SubjectAssignment?[] Slots { get; set; } = [];
}

public sealed class SubjectAssignment
{
    public SubjectAssignment(string subject, string teacher, int periodsPerWeek)
    {
        Subject = subject;
        Teacher = teacher;
        PeriodsPerWeek = periodsPerWeek;
        Remaining = periodsPerWeek;
    }

    public string Subject { get; }
    public string Teacher { get; }
    public int PeriodsPerWeek { get; set; }
    public int Remaining { get; set; }
}
