using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.RateLimiting;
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
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("AuthLoginLimiter", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 15,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});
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
builder.Services.AddErpScreenServices();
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
app.UseRateLimiter();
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
app.MapGet("/api/erp/context", async (ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    var records = database.GetCollection<ErpRecord>("erpRecords");
    var contextModuleIds = new[]
    {
        "setup-organization-profile",
        "setup-branch-master",
        "setup-academic-session",
        "setup-classes-sections",
        "classes-sections",
        "setup-subjects-streams",
        "subjects",
        "setup-working-days",
        "setup-system-preferences",
        "departments-designations",
        "roles-permissions",
        "fee-structures",
        "hostel-house-master",
        "transport-routes",
        "employees",
        "student-directory"
    };
    var matchingRecords = await records
        .Find(Builders<ErpRecord>.Filter.In(record => record.ModuleId, contextModuleIds))
        .Limit(2000)
        .ToListAsync(cancellationToken);

    var profile = matchingRecords
        .Where(r => r.ModuleId == "setup-organization-profile")
        .OrderByDescending(r => r.UpdatedAtUtc)
        .FirstOrDefault();

    var branches = matchingRecords
        .Where(r => r.ModuleId == "setup-branch-master")
        .Select(r => new
        {
            code = ReadErpField(r, "branchCode"),
            name = ReadErpField(r, "branchName") is { Length: > 0 } n ? n : r.Title,
            board = ReadErpField(r, "board"),
            principalName = ReadErpField(r, "principalName"),
            active = !string.Equals(ReadErpField(r, "branchStatus"), "false", StringComparison.OrdinalIgnoreCase)
        })
        .Where(b => b.active && (!string.IsNullOrWhiteSpace(b.code) || !string.IsNullOrWhiteSpace(b.name)))
        .ToList();

    var sessionRecords = matchingRecords
        .Where(r => r.ModuleId == "setup-academic-session")
        .OrderByDescending(r => string.Equals(ReadErpField(r, "activeSession"), "true", StringComparison.OrdinalIgnoreCase))
        .ThenByDescending(r => r.UpdatedAtUtc)
        .ToList();
    var activeSessionRecord = sessionRecords.FirstOrDefault(r =>
            string.Equals(ReadErpField(r, "activeSession"), "true", StringComparison.OrdinalIgnoreCase))
        ?? sessionRecords.FirstOrDefault();
    var sessionTitles = sessionRecords
        .Select(r => ReadErpField(r, "sessionTitle") is { Length: > 0 } y ? y : r.Title)
        .Where(s => !string.IsNullOrWhiteSpace(s))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var classRecords = matchingRecords
        .Where(r => r.ModuleId is "setup-classes-sections" or "classes-sections")
        .OrderBy(r => int.TryParse(ReadErpField(r, "promotionOrder"), out var order) ? order : int.MaxValue)
        .ThenBy(r => ReadErpField(r, "className") is { Length: > 0 } cn ? cn : ReadErpField(r, "grade"), StringComparer.OrdinalIgnoreCase)
        .ToList();

    var classes = classRecords
        .Select(r => ReadErpField(r, "className") is { Length: > 0 } c ? c : ReadErpField(r, "grade"))
        .Where(c => !string.IsNullOrWhiteSpace(c))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var allSections = new List<string>();
    var classSections = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
    foreach (var rec in classRecords)
    {
        var className = ReadErpField(rec, "className") is { Length: > 0 } cn ? cn : ReadErpField(rec, "grade");
        var rawSections = ReadErpField(rec, "sections") is { Length: > 0 } secs ? secs : ReadErpField(rec, "section");
        if (string.IsNullOrWhiteSpace(rawSections)) continue;
        var split = rawSections
            .Split([',', '/', ';', '|'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(s => !string.IsNullOrWhiteSpace(s));
        foreach (var sec in split)
        {
            if (!allSections.Contains(sec, StringComparer.OrdinalIgnoreCase))
            {
                allSections.Add(sec);
            }
            if (!string.IsNullOrWhiteSpace(className))
            {
                if (!classSections.TryGetValue(className, out var list))
                {
                    list = [];
                    classSections[className] = list;
                }
                if (!list.Contains(sec, StringComparer.OrdinalIgnoreCase))
                {
                    list.Add(sec);
                }
            }
        }
    }

    var subjects = matchingRecords
        .Where(r => r.ModuleId is "setup-subjects-streams" or "subjects")
        .Select(r => ReadErpField(r, "subjectName"))
        .Where(s => !string.IsNullOrWhiteSpace(s))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var teachers = matchingRecords
        .Where(r => r.ModuleId == "employees")
        .Select(r => ReadErpField(r, "fullName") is { Length: > 0 } name ? name : r.Title)
        .Where(t => !string.IsNullOrWhiteSpace(t))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var departments = matchingRecords
        .Where(r => r.ModuleId == "departments-designations")
        .Select(r => ReadErpField(r, "departmentName") is { Length: > 0 } d ? d : r.Title)
        .Where(d => !string.IsNullOrWhiteSpace(d))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var designations = matchingRecords
        .Where(r => r.ModuleId == "departments-designations")
        .Select(r => ReadErpField(r, "designationName"))
        .Where(d => !string.IsNullOrWhiteSpace(d))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var customRoles = matchingRecords
        .Where(r => r.ModuleId == "roles-permissions")
        .Select(r => ReadErpField(r, "roleName") is { Length: > 0 } rn ? rn : r.Title)
        .Where(rn => !string.IsNullOrWhiteSpace(rn))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var feeHeads = matchingRecords
        .Where(r => r.ModuleId == "fee-structures")
        .Select(r => ReadErpField(r, "feeType") is { Length: > 0 } fh ? fh : r.Title)
        .Where(fh => !string.IsNullOrWhiteSpace(fh))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var hostelHouses = matchingRecords
        .Where(r => r.ModuleId == "hostel-house-master")
        .Select(r => ReadErpField(r, "houseName") is { Length: > 0 } hh ? hh : r.Title)
        .Where(hh => !string.IsNullOrWhiteSpace(hh))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var transportRoutes = matchingRecords
        .Where(r => r.ModuleId == "transport-routes")
        .Select(r => ReadErpField(r, "routeName") is { Length: > 0 } tr ? tr : r.Title)
        .Where(tr => !string.IsNullOrWhiteSpace(tr))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var prefsRecord = matchingRecords
        .Where(r => r.ModuleId == "setup-system-preferences")
        .OrderByDescending(r => r.UpdatedAtUtc)
        .FirstOrDefault();

    var holidays = matchingRecords
        .Where(r => r.ModuleId == "setup-working-days")
        .Select(r => new
        {
            name = ReadErpField(r, "holidayName") is { Length: > 0 } h ? h : r.Title,
            from = ReadErpField(r, "holidayFrom"),
            to = ReadErpField(r, "holidayTo"),
            type = ReadErpField(r, "holidayType"),
            weeklyOffDays = ReadErpField(r, "weeklyOffDays")
        })
        .ToList();

    var weeklyOffRaw = prefsRecord is not null ? ReadErpField(prefsRecord, "weeklyOffDays") : "";
    if (string.IsNullOrWhiteSpace(weeklyOffRaw))
    {
        weeklyOffRaw = string.Join(", ", holidays.Select(h => h.weeklyOffDays).Where(w => !string.IsNullOrWhiteSpace(w)));
    }
    var weeklyOffDays = weeklyOffRaw
        .Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    var studentRecords = matchingRecords.Where(r => r.ModuleId == "student-directory").ToList();
    var students = studentRecords
        .Select(r => new
        {
            fullName = ReadErpField(r, "fullName") is { Length: > 0 } sn ? sn : r.Title,
            grade = ReadErpField(r, "grade"),
            section = ReadErpField(r, "section"),
            studentNumber = ReadErpField(r, "studentNumber"),
            guardian = ReadErpField(r, "guardian"),
            phone = ReadErpField(r, "phone")
        })
        .Where(s => !string.IsNullOrWhiteSpace(s.fullName))
        .Take(500)
        .ToList();

    var feePlans = matchingRecords
        .Where(r => r.ModuleId == "fee-structures")
        .Select(r => new
        {
            feeType = ReadErpField(r, "feeType") is { Length: > 0 } ft ? ft : r.Title,
            applicableClasses = ReadErpField(r, "applicableClasses"),
            amount = ReadErpField(r, "amount")
        })
        .ToList();

    var hasDemoData = await records.CountDocumentsAsync(
        Builders<ErpRecord>.Filter.Eq("fields.isDemoData", "true"),
        cancellationToken: cancellationToken) > 0;

    var studentCount = studentRecords.Count;
    var pendingApprovalsCount = await HrmsService.CountActivePendingApprovalsAsync(database, cancellationToken);

    return Results.Ok(new
    {
        school = new
        {
            name = profile is not null ? (ReadErpField(profile, "trustName") is { Length: > 0 } s ? s : profile.Title) : "",
            email = profile is not null ? ReadErpField(profile, "headOfficeEmail") : "",
            phone = profile is not null ? ReadErpField(profile, "headOfficePhone") : "",
            address = profile is not null ? ReadErpField(profile, "headOfficeAddress") : "",
            website = profile is not null ? ReadErpField(profile, "websiteUrl") : "",
            logoUrl = profile is not null ? ReadErpField(profile, "organizationLogo") : ""
        },
        branches,
        sessions = sessionTitles,
        activeSession = activeSessionRecord is not null ? (ReadErpField(activeSessionRecord, "sessionTitle") is { Length: > 0 } y ? y : activeSessionRecord.Title) : "",
        classes,
        sections = allSections,
        classSections,
        subjects,
        teachers,
        departments,
        designations,
        roles = customRoles,
        feeHeads,
        feePlans,
        students,
        hostelHouses,
        transportRoutes,
        holidays,
        hasDemoData,
        systemPreferences = new
        {
            language = prefsRecord is not null ? ReadErpField(prefsRecord, "systemLanguage") : "",
            currency = prefsRecord is not null ? ReadErpField(prefsRecord, "currency") : "",
            dateFormat = prefsRecord is not null ? ReadErpField(prefsRecord, "dateFormat") : "",
            attendanceMode = prefsRecord is not null ? ReadErpField(prefsRecord, "attendanceMode") : "",
            weeklyOffDays,
            admissionPrefix = prefsRecord is not null ? ReadErpField(prefsRecord, "admissionPrefix") : "",
            feeReceiptPrefix = prefsRecord is not null ? ReadErpField(prefsRecord, "feeReceiptPrefix") : ""
        },
        pendingApprovalsCount,
        checklist = new
        {
            hasProfile = profile is not null,
            hasBranch = branches.Count > 0,
            hasSession = sessionRecords.Count > 0,
            hasClasses = classes.Count > 0,
            hasStaff = teachers.Count > 0,
            hasStudents = studentCount > 0
        }
    });
});

app.MapGet("/api/public/school-setup", async (IMongoDatabase database, CancellationToken cancellationToken) =>
{
    var records = database.GetCollection<ErpRecord>("erpRecords");
    var publicIds = new[]
    {
        "setup-organization-profile",
        "setup-branch-master",
        "setup-academic-session",
        "setup-classes-sections",
        "classes-sections"
    };
    var list = await records
        .Find(Builders<ErpRecord>.Filter.In(r => r.ModuleId, publicIds))
        .Limit(500)
        .ToListAsync(cancellationToken);

    var profile = list.Where(r => r.ModuleId == "setup-organization-profile")
        .OrderByDescending(r => r.UpdatedAtUtc)
        .FirstOrDefault();
    var activeSessionRecord = list.Where(r => r.ModuleId == "setup-academic-session")
        .OrderByDescending(r => string.Equals(ReadErpField(r, "activeSession"), "true", StringComparison.OrdinalIgnoreCase))
        .ThenByDescending(r => r.UpdatedAtUtc)
        .FirstOrDefault();
    var classes = list.Where(r => r.ModuleId is "setup-classes-sections" or "classes-sections")
        .OrderBy(r => int.TryParse(ReadErpField(r, "promotionOrder"), out var order) ? order : int.MaxValue)
        .Select(r => ReadErpField(r, "className") is { Length: > 0 } c ? c : ReadErpField(r, "grade"))
        .Where(c => !string.IsNullOrWhiteSpace(c))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();
    var branches = list.Where(r => r.ModuleId == "setup-branch-master")
        .Where(r => !string.Equals(ReadErpField(r, "branchStatus"), "false", StringComparison.OrdinalIgnoreCase))
        .Select(r => ReadErpField(r, "branchName") is { Length: > 0 } n ? n : r.Title)
        .Where(n => !string.IsNullOrWhiteSpace(n))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToList();

    return Results.Ok(new
    {
        school = new
        {
            name = profile is not null ? (ReadErpField(profile, "trustName") is { Length: > 0 } s ? s : profile.Title) : "",
            email = profile is not null ? ReadErpField(profile, "headOfficeEmail") : "",
            phone = profile is not null ? ReadErpField(profile, "headOfficePhone") : "",
            address = profile is not null ? ReadErpField(profile, "headOfficeAddress") : "",
            website = profile is not null ? ReadErpField(profile, "websiteUrl") : "",
            logoUrl = profile is not null ? ReadErpField(profile, "organizationLogo") : ""
        },
        activeSession = activeSessionRecord is not null
            ? (ReadErpField(activeSessionRecord, "sessionTitle") is { Length: > 0 } y ? y : activeSessionRecord.Title)
            : "",
        classes,
        branches
    });
}).AllowAnonymous();
app.MapGet("/api/erp/module-dashboard/{moduleId}", async (
    string moduleId,
    HttpContext httpContext,
    ClaimsPrincipal user,
    IMongoDatabase database,
    CancellationToken cancellationToken) =>
{
    if (user.IsInRole("Student"))
    {
        return Results.Forbid();
    }

    var branchCode = (httpContext.Request.Headers["X-Branch-Code"].FirstOrDefault() ?? string.Empty).Trim();
    var filterByBranch = !string.IsNullOrEmpty(branchCode) && !branchCode.Equals("ALL", StringComparison.OrdinalIgnoreCase);

    var moduleScreenGroups = new Dictionary<string, (string ScreenId, string Label)[]>(StringComparer.OrdinalIgnoreCase)
    {
        ["setup"] = [
            ("setup-organization-profile", "School profile"),
            ("setup-branch-master", "Branches"),
            ("setup-academic-session", "Academic years"),
            ("setup-classes-sections", "Classes"),
            ("setup-subjects-streams", "Subjects"),
            ("setup-working-days", "Holidays"),
        ],
        ["admissions"] = [
            ("enquiry-inbox", "Enquiries"),
            ("applications", "Applications"),
            ("student-directory", "Students"),
            ("guardians-contacts", "Guardians"),
            ("transfers-alumni", "Transfers"),
        ],
        ["finance"] = [
            ("fee-structures", "Fee plans"),
            ("fee-collection", "Fee receipts"),
            ("dues-reminders", "Pending dues"),
            ("scholarships", "Scholarships"),
            ("expenses", "Expenses"),
        ],
        ["lms"] = [
            ("classes-sections", "Classes"),
            ("subjects", "Subjects"),
            ("study-materials", "Study notes"),
            ("homework-assignments", "Homework"),
            ("question-bank", "Question bank"),
            ("examinations", "Exams"),
            ("exam-results", "Results"),
        ],
        ["hrms"] = [
            ("employees", "Staff directory"),
            ("departments-designations", "Departments"),
            ("leave-requests", "Leave requests"),
            ("salary-structures", "Salary plans"),
            ("payroll-processing", "Payroll"),
        ],
        ["communication"] = [
            ("notices", "Notices"),
            ("events-calendar", "Events"),
            ("parent-messages", "Messages"),
        ],
        ["transport"] = [
            ("transport-vehicles", "Vehicles"),
            ("transport-routes", "Routes"),
            ("transport-student-allocation", "Allocations"),
            ("transport-trip-log", "Trip logs"),
        ],
        ["library"] = [
            ("library-catalogue", "Books"),
            ("library-members", "Members"),
            ("library-issue", "Issued"),
            ("library-policies", "Rules"),
            ("library-reports", "Overdue"),
        ],
        ["hostel"] = [
            ("hostel-house-master", "Hostels"),
            ("hostel-room-master", "Rooms"),
            ("hostel-allotment", "Allotments"),
            ("hostel-roll-call", "Roll call"),
            ("hostel-mess", "Mess & notices"),
        ],
        ["user-management"] = [
            ("user-accounts", "Users"),
            ("roles-permissions", "Roles"),
            ("role-menu-permissions", "Permissions"),
            ("user-branch-access", "Branch access"),
            ("security-audit-logs", "Audit logs"),
        ],
    };

    var globalModules = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "setup-organization-profile", "setup-branch-master", "setup-academic-session",
        "setup-system-preferences", "setup-subjects-streams", "roles-permissions",
        "role-menu-permissions", "user-accounts", "user-branch-access", "security-audit-logs"
    };

    var screens = moduleScreenGroups.TryGetValue(moduleId, out var found)
        ? found
        : Array.Empty<(string ScreenId, string Label)>();
    var screenIds = screens.Select(s => s.ScreenId).ToArray();

    var recordsCollection = database.GetCollection<ErpRecord>("erpRecords");
    var filter = Builders<ErpRecord>.Filter.In(r => r.ModuleId, screenIds);
    if (filterByBranch)
    {
        var branchUpper = branchCode.ToUpperInvariant();
        filter &= Builders<ErpRecord>.Filter.Or(
            Builders<ErpRecord>.Filter.In(r => r.ModuleId, globalModules),
            Builders<ErpRecord>.Filter.Eq(r => r.BranchCode, branchUpper),
            Builders<ErpRecord>.Filter.Eq(r => r.BranchCode, null),
            Builders<ErpRecord>.Filter.Eq(r => r.BranchCode, string.Empty));
    }

    var records = await recordsCollection.Find(filter)
        .SortByDescending(r => r.UpdatedAtUtc)
        .Limit(2000)
        .ToListAsync(cancellationToken);

    var countsByScreen = records
        .GroupBy(r => r.ModuleId, StringComparer.OrdinalIgnoreCase)
        .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

    var series = screens
        .Select(s => new { label = s.Label, count = countsByScreen.GetValueOrDefault(s.ScreenId, 0) })
        .ToList();

    if (moduleId.Equals("lms", StringComparison.OrdinalIgnoreCase))
    {
        var videoCount = (int)await database.GetCollection<BsonDocument>("recordedLessons.files")
            .CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty, cancellationToken: cancellationToken);
        series.Add(new { label = "Video lessons", count = videoCount });
    }
    if (moduleId.Equals("admissions", StringComparison.OrdinalIgnoreCase))
    {
        var publicEnquiries = (int)await database.GetCollection<AdmissionEnquiry>("admissionEnquiries")
            .CountDocumentsAsync(FilterDefinition<AdmissionEnquiry>.Empty, cancellationToken: cancellationToken);
        if (publicEnquiries > 0)
        {
            series.Add(new { label = "Web enquiries", count = publicEnquiries });
        }
    }

    var totalRecords = series.Sum(s => s.count);
    var activeCount = records.Count(r =>
        r.Status.Equals("Active", StringComparison.OrdinalIgnoreCase) ||
        r.Status.Equals("Approved", StringComparison.OrdinalIgnoreCase) ||
        r.Status.Equals("Completed", StringComparison.OrdinalIgnoreCase));
    var pendingCount = records.Count(r =>
        r.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase) ||
        r.Status.Equals("New", StringComparison.OrdinalIgnoreCase));

    var statusBreakdown = records
        .GroupBy(r => string.IsNullOrWhiteSpace(r.Status) ? "Active" : r.Status.Trim())
        .Select(g => new { label = g.Key, count = g.Count() })
        .OrderByDescending(g => g.count)
        .Take(5)
        .ToList();

    var recent = records
        .Take(5)
        .Select(r => new
        {
            id = r.Id,
            title = r.Title,
            moduleId = r.ModuleId,
            status = r.Status,
            updatedAtUtc = r.UpdatedAtUtc
        })
        .ToList();

    return Results.Ok(new
    {
        moduleId,
        totalRecords,
        activeCount,
        pendingCount,
        screensConfigured = series.Count(s => s.count > 0),
        totalScreens = series.Count,
        series,
        statusBreakdown,
        recent
    });
});
app.MapAuthEndpoints();
app.MapHrmsEndpoints();
app.MapQuizEndpoints();
app.MapErpModuleEndpoints();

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

    var now = DateTime.UtcNow;
    await database.GetCollection<ErpRecord>("erpRecords").InsertOneAsync(
        new ErpRecord
        {
            ModuleId = "enquiry-inbox",
            BranchCode = string.Empty,
            Title = enquiry.StudentName,
            Status = "New",
            Fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["parentName"] = enquiry.ParentName,
                ["studentName"] = enquiry.StudentName,
                ["phone"] = enquiry.Phone,
                ["email"] = enquiry.Email,
                ["grade"] = enquiry.Grade,
                ["branch"] = "All branches",
                ["status"] = "New"
            },
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        },
        cancellationToken: cancellationToken);

    return Results.Created($"/api/admission-enquiries/{enquiry.Id}", new { enquiry.Id, enquiry.Status });
}).AllowAnonymous();

app.MapPost("/api/setup/files", async (
    IFormFile file,
    ClaimsPrincipal user,
    IMongoDatabase database,
    CancellationToken cancellationToken) =>
{
    var allowed = user.IsInRole("SuperAdmin") ||
                  await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "setup-organization-profile", "canCreate", cancellationToken) ||
                  await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "setup-organization-profile", "canEdit", cancellationToken);
    if (!allowed)
    {
        return Results.Forbid();
    }
    if (file is null || file.Length is <= 0 or > 5 * 1024 * 1024)
    {
        return Results.BadRequest(new { message = "Upload a PNG, JPG, or SVG image up to 5 MB." });
    }
    var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
    var contentType = ext switch
    {
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".svg" => "image/svg+xml",
        _ => null
    };
    if (contentType is null)
    {
        return Results.BadRequest(new { message = "Only PNG, JPG, or SVG logos are supported." });
    }

    var bucket = new GridFSBucket(database, new GridFSBucketOptions { BucketName = "setupFiles" });
    var metadata = new BsonDocument
    {
        { "contentType", contentType },
        { "originalName", Path.GetFileName(file.FileName) },
        { "uploadedAtUtc", DateTime.UtcNow }
    };
    await using var stream = file.OpenReadStream();
    var fileId = await bucket.UploadFromStreamAsync(
        $"{Guid.NewGuid():N}{ext}",
        stream,
        new GridFSUploadOptions { Metadata = metadata },
        cancellationToken);
    return Results.Ok(new
    {
        fileId = fileId.ToString(),
        fileName = Path.GetFileName(file.FileName),
        url = $"/api/setup/files/{fileId}"
    });
}).DisableAntiforgery();

app.MapGet("/api/setup/files/{fileId}", async (
    string fileId,
    IMongoDatabase database,
    HttpContext httpContext,
    CancellationToken cancellationToken) =>
{
    if (!ObjectId.TryParse(fileId, out var objectId))
    {
        return Results.NotFound();
    }
    var bucket = new GridFSBucket(database, new GridFSBucketOptions { BucketName = "setupFiles" });
    try
    {
        var downloadStream = await bucket.OpenDownloadStreamAsync(objectId, cancellationToken: cancellationToken);
        var contentType = downloadStream.FileInfo.Metadata?.GetValue("contentType", "application/octet-stream").AsString ?? "application/octet-stream";
        httpContext.Response.Headers.CacheControl = "public, max-age=86400";
        return Results.Stream(downloadStream, contentType, enableRangeProcessing: false);
    }
    catch (GridFSFileNotFoundException)
    {
        return Results.NotFound();
    }
}).AllowAnonymous();

app.MapPost("/api/setup/demo-data", async (ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    if (!user.IsInRole("SuperAdmin"))
    {
        return Results.Forbid();
    }

    var collection = database.GetCollection<ErpRecord>("erpRecords");
    var existingDemo = await collection.CountDocumentsAsync(
        Builders<ErpRecord>.Filter.Eq("fields.isDemoData", "true"),
        cancellationToken: cancellationToken);
    if (existingDemo > 0)
    {
        return Results.Ok(new { message = "Sample school demo data is already loaded.", insertedCount = 0 });
    }

    var now = DateTime.UtcNow;
    ErpRecord MakeDemo(string moduleId, string branchCode, string title, string status, Dictionary<string, string> fields)
    {
        fields["isDemoData"] = "true";
        return new ErpRecord
        {
            ModuleId = moduleId,
            BranchCode = branchCode,
            Title = title,
            Status = status,
            Fields = fields,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }

    var demoRecords = new List<ErpRecord>
    {
        MakeDemo("setup-organization-profile", "", "Demo Sunrise Public School", "Active", new()
        {
            ["trustName"] = "Sunrise Public School (Demo)",
            ["registrationNumber"] = "REG-DEMO-2026",
            ["headOfficeEmail"] = "office@sunriseschool.edu.in",
            ["headOfficePhone"] = "+91 11 4567 8900",
            ["headOfficeAddress"] = "Sector 12, Model Town, New Delhi",
            ["websiteUrl"] = "https://sunriseschool.edu.in"
        }),
        MakeDemo("setup-branch-master", "", "Main Campus", "Active", new()
        {
            ["branchName"] = "Main Campus",
            ["branchCode"] = "MAIN-01",
            ["board"] = "CBSE",
            ["principalName"] = "Dr. Meera Nair",
            ["branchAddress"] = "Sector 12, New Delhi",
            ["branchStatus"] = "true"
        }),
        MakeDemo("setup-academic-session", "", "2025-26", "Active", new()
        {
            ["sessionTitle"] = "2025-26",
            ["sessionCode"] = "AY25-26",
            ["sessionStartDate"] = "2025-04-01",
            ["sessionEndDate"] = "2026-03-31",
            ["activeSession"] = "true"
        }),
        MakeDemo("setup-classes-sections", "MAIN-01", "Grade 1", "Active", new()
        {
            ["className"] = "Grade 1", ["promotionOrder"] = "1", ["sections"] = "A, B", ["sectionCapacity"] = "35", ["branch"] = "MAIN-01 (Main Campus)"
        }),
        MakeDemo("setup-classes-sections", "MAIN-01", "Grade 5", "Active", new()
        {
            ["className"] = "Grade 5", ["promotionOrder"] = "5", ["sections"] = "A, B", ["sectionCapacity"] = "35", ["branch"] = "MAIN-01 (Main Campus)"
        }),
        MakeDemo("setup-classes-sections", "MAIN-01", "Grade 8", "Active", new()
        {
            ["className"] = "Grade 8", ["promotionOrder"] = "8", ["sections"] = "A, B, C", ["sectionCapacity"] = "40", ["branch"] = "MAIN-01 (Main Campus)"
        }),
        MakeDemo("setup-subjects-streams", "", "Mathematics", "Active", new()
        {
            ["subjectName"] = "Mathematics", ["subjectCode"] = "MATH-01", ["subjectType"] = "Theory", ["subjectCategory"] = "Core", ["includeInGpa"] = "true"
        }),
        MakeDemo("setup-subjects-streams", "", "Science", "Active", new()
        {
            ["subjectName"] = "Science", ["subjectCode"] = "SCI-02", ["subjectType"] = "Theory + Practical", ["subjectCategory"] = "Core", ["includeInGpa"] = "true"
        }),
        MakeDemo("setup-subjects-streams", "", "English", "Active", new()
        {
            ["subjectName"] = "English", ["subjectCode"] = "ENG-03", ["subjectType"] = "Theory", ["subjectCategory"] = "Core", ["includeInGpa"] = "true"
        }),
        MakeDemo("setup-system-preferences", "", "School Defaults", "Active", new()
        {
            ["systemLanguage"] = "English", ["currency"] = "INR (₹)", ["dateFormat"] = "DD-MM-YYYY",
            ["attendanceMode"] = "Daily once (Morning)", ["weeklyOffDays"] = "Sunday", ["admissionPrefix"] = "SPS-", ["feeReceiptPrefix"] = "REC-"
        }),
        MakeDemo("departments-designations", "MAIN-01", "Academics · Senior Teacher", "Active", new()
        {
            ["departmentName"] = "Academics", ["designationName"] = "Senior Teacher"
        }),
        MakeDemo("enquiry-inbox", "MAIN-01", "Aarav Sharma", "Pending", new()
        {
            ["studentName"] = "Aarav Sharma", ["parentName"] = "Rajeev Sharma", ["phone"] = "+91 98110 22334", ["email"] = "rajeev@example.com", ["grade"] = "Grade 8", ["status"] = "Pending"
        }),
        MakeDemo("student-directory", "MAIN-01", "Diya Kapoor", "Active", new()
        {
            ["studentNumber"] = "SPS-2026-101", ["fullName"] = "Diya Kapoor", ["grade"] = "Grade 8", ["section"] = "A", ["guardian"] = "Neha Kapoor", ["phone"] = "+91 98765 11223", ["status"] = "Active"
        }),
        MakeDemo("student-directory", "MAIN-01", "Rohan Verma", "Active", new()
        {
            ["studentNumber"] = "SPS-2026-102", ["fullName"] = "Rohan Verma", ["grade"] = "Grade 1", ["section"] = "A", ["guardian"] = "Suresh Verma", ["phone"] = "+91 99100 44556", ["status"] = "Active"
        }),
        MakeDemo("fee-structures", "MAIN-01", "Monthly Tuition Fee", "Active", new()
        {
            ["feeType"] = "Monthly Tuition Fee", ["applicableClasses"] = "Grade 8", ["amount"] = "4500", ["frequency"] = "Monthly", ["academicYear"] = "2025-26"
        }),
        MakeDemo("fee-collection", "MAIN-01", "SPS-2026-101 · Diya Kapoor", "Completed", new()
        {
            ["receiptNumber"] = "REC-2026-001", ["studentName"] = "Diya Kapoor", ["grade"] = "Grade 8", ["amountPaid"] = "4500", ["paymentMethod"] = "UPI / Online", ["status"] = "Completed"
        }),
        MakeDemo("notices", "MAIN-01", "Parent-Teacher Meeting Next Saturday", "Active", new()
        {
            ["title"] = "Parent-Teacher Meeting Next Saturday", ["audience"] = "Parents", ["publishDate"] = now.ToString("yyyy-MM-dd"), ["status"] = "Active"
        }),
        MakeDemo("library-catalogue", "MAIN-01", "NCERT Mathematics Class 8", "Active", new()
        {
            ["bookTitle"] = "NCERT Mathematics Class 8", ["author"] = "NCERT", ["isbn"] = "978-8174508140", ["category"] = "Mathematics", ["copies"] = "25"
        }),
        MakeDemo("transport-routes", "MAIN-01", "Route R1 · Model Town Loop", "Active", new()
        {
            ["routeName"] = "Route R1 · Model Town Loop", ["routeCode"] = "R1", ["stops"] = "Gate 1, Sector 12, School Campus", ["monthlyFee"] = "1800"
        }),
        MakeDemo("hostel-house-master", "MAIN-01", "Tagore House", "Active", new()
        {
            ["houseName"] = "Tagore House", ["hostelType"] = "Boys", ["warden"] = "Ramesh Tiwari", ["capacity"] = "60"
        })
    };

    await collection.InsertManyAsync(demoRecords, cancellationToken: cancellationToken);
    await SecurityAuditLogger.WriteAsync(database, user.Identity?.Name ?? "SuperAdmin", "Demo Data", "Loaded", $"Seeded {demoRecords.Count} sample demo records.", "ALL", cancellationToken);
    return Results.Ok(new { message = $"Loaded {demoRecords.Count} sample school records for presentation.", insertedCount = demoRecords.Count });
});

app.MapDelete("/api/setup/demo-data", async (ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    if (!user.IsInRole("SuperAdmin"))
    {
        return Results.Forbid();
    }

    var collection = database.GetCollection<ErpRecord>("erpRecords");
    var result = await collection.DeleteManyAsync(
        Builders<ErpRecord>.Filter.Eq("fields.isDemoData", "true"),
        cancellationToken);
    await SecurityAuditLogger.WriteAsync(database, user.Identity?.Name ?? "SuperAdmin", "Demo Data", "Cleared", $"Removed {result.DeletedCount} sample demo records.", "ALL", cancellationToken);
    return Results.Ok(new { message = $"Cleared {result.DeletedCount} demo records cleanly.", deletedCount = result.DeletedCount });
});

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

app.MapGet("/api/lms/timetables", async (string academicYear, ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    var allowed = user.IsInRole("SuperAdmin") ||
                  user.IsInRole("Teacher") ||
                  user.IsInRole("Student") ||
                  await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "auto-timetable-generation", "canView", cancellationToken) ||
                  await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "timetable", "canView", cancellationToken);
    if (!allowed)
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
    var allowed = user.IsInRole("SuperAdmin") ||
                  await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "auto-timetable-generation", "canCreate", cancellationToken) ||
                  await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "auto-timetable-generation", "canEdit", cancellationToken);
    if (!allowed)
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

app.MapGet("/api/lms/recorded-lessons", async (HttpContext httpContext, ClaimsPrincipal user, IMongoDatabase database, CancellationToken cancellationToken) =>
{
    var allowed = user.IsInRole("SuperAdmin") ||
                  user.IsInRole("Teacher") ||
                  user.IsInRole("Student") ||
                  await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "recorded-lessons", "canView", cancellationToken);
    if (!allowed)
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
        Description = ReadMetadata(file, "description"),
        BranchCode = ReadMetadata(file, "branchCode"),
        ContentType = ReadMetadata(file, "contentType"),
        Size = file.GetValue("length", 0).ToInt64(),
        UploadedAtUtc = file.GetValue("uploadDate", BsonNull.Value).ToString()
    });
    var activeBranch = (httpContext.Request.Headers["X-Branch-Code"].FirstOrDefault() ?? string.Empty).Trim();
    if (!string.IsNullOrEmpty(activeBranch) && !activeBranch.Equals("ALL", StringComparison.OrdinalIgnoreCase))
    {
        lessons = lessons.Where(lesson =>
            string.IsNullOrWhiteSpace(lesson.BranchCode) ||
            string.Equals(lesson.BranchCode, activeBranch, StringComparison.OrdinalIgnoreCase));
    }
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
    HttpContext httpContext,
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
    var allowed = user.IsInRole("SuperAdmin") ||
                  user.IsInRole("Teacher") ||
                  await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "recorded-lessons", "canCreate", cancellationToken);
    if (!allowed)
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

    var branchCode = (httpContext.Request.Headers["X-Branch-Code"].FirstOrDefault() ?? string.Empty).Trim();
    if (branchCode.Equals("ALL", StringComparison.OrdinalIgnoreCase))
    {
        branchCode = string.Empty;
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
        { "branchCode", branchCode },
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
    var allowed = user.IsInRole("SuperAdmin") ||
                  user.IsInRole("Teacher") ||
                  user.IsInRole("Student") ||
                  await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "recorded-lessons", "canView", cancellationToken);
    if (!allowed)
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
    var allowed = user.IsInRole("SuperAdmin") ||
                  user.IsInRole("Teacher") ||
                  await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "recorded-lessons", "canDelete", cancellationToken);
    if (!allowed)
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

static bool IsSchoolAdministrator(ClaimsPrincipal user) =>
    user.IsInRole("SuperAdmin") || user.IsInRole("Principal");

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
    public string DatabaseName { get; set; } = "school_erp_prod";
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

public sealed record AdmissionEnquiryRequest(string ParentName, string StudentName, string Email, string Phone, string Grade);
public sealed record CreateStudentRequest(string FullName, string StudentNumber, string Grade, string Section);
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
