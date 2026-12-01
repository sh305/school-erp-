using System.Security.Claims;
using MongoDB.Bson;
using MongoDB.Driver;

public static class QuizEndpoints
{
    /// <summary>Maps authenticated student quiz submission and teacher/admin result endpoints.</summary>
    public static IEndpointRouteBuilder MapQuizEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/lms/quizzes/{quizRecordId}/attempts", async Task<IResult> (
            string quizRecordId,
            QuizAttemptRequest request,
            ClaimsPrincipal user,
            IMongoDatabase database,
            CancellationToken cancellationToken) =>
        {
            if (!user.IsInRole("Student"))
            {
                return Results.Forbid();
            }
            if (!ObjectId.TryParse(quizRecordId, out _) ||
                request.SelectedOption is not ("A" or "B" or "C" or "D"))
            {
                return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Choose one valid quiz option.");
            }

            var record = await database.GetCollection<ErpRecord>("erpRecords")
                .Find(item => item.Id == quizRecordId && item.ModuleId == "lms-quizzes")
                .FirstOrDefaultAsync(cancellationToken);
            if (record is null ||
                !ClassMatches(record, user.FindFirstValue("grade"), user.FindFirstValue("section")))
            {
                return Results.NotFound();
            }

            if (!record.Fields.TryGetValue("correctOption", out var correctOption) ||
                correctOption is not ("A" or "B" or "C" or "D"))
            {
                return Results.Problem(statusCode: StatusCodes.Status409Conflict, title: "This quiz has no valid answer key.");
            }

            var attempt = new LmsQuizAttempt
            {
                QuizRecordId = quizRecordId,
                StudentAccountId = user.FindFirstValue(ClaimTypes.NameIdentifier)!,
                SelectedOption = request.SelectedOption,
                IsCorrect = string.Equals(request.SelectedOption, correctOption, StringComparison.Ordinal),
                SubmittedAtUtc = DateTime.UtcNow
            };
            await database.GetCollection<LmsQuizAttempt>("lmsQuizAttempts")
                .InsertOneAsync(attempt, cancellationToken: cancellationToken);

            return Results.Created(
                $"/api/lms/quizzes/{quizRecordId}/attempts/{attempt.Id}",
                ToResponse(attempt));
        })
            .WithName("SubmitStudentQuizAttempt")
            .WithSummary("Save and grade a student's answer to a quiz in their assigned class.")
            .Produces<QuizAttemptResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .Produces(StatusCodes.Status404NotFound);

        endpoints.MapGet("/api/lms/quizzes/{quizRecordId}/attempts", async (
            string quizRecordId,
            ClaimsPrincipal user,
            IMongoDatabase database,
            CancellationToken cancellationToken) =>
        {
            if (!ObjectId.TryParse(quizRecordId, out _))
            {
                return Results.NotFound();
            }

            var record = await database.GetCollection<ErpRecord>("erpRecords")
                .Find(item => item.Id == quizRecordId && item.ModuleId == "lms-quizzes")
                .FirstOrDefaultAsync(cancellationToken);
            if (record is null)
            {
                return Results.NotFound();
            }

            var filter = Builders<LmsQuizAttempt>.Filter.Eq(item => item.QuizRecordId, quizRecordId);
            if (user.IsInRole("Student"))
            {
                if (!ClassMatches(record, user.FindFirstValue("grade"), user.FindFirstValue("section")))
                {
                    return Results.NotFound();
                }
                filter &= Builders<LmsQuizAttempt>.Filter.Eq(
                    item => item.StudentAccountId, user.FindFirstValue(ClaimTypes.NameIdentifier));
            }
            else if (user.IsInRole("Teacher"))
            {
                if (!ClassMatches(record, user.FindFirstValue("grade"), user.FindFirstValue("section")))
                {
                    return Results.NotFound();
                }
            }
            else if (!user.IsInRole("SuperAdmin") && !user.IsInRole("Principal"))
            {
                return Results.Forbid();
            }

            var attempts = await database.GetCollection<LmsQuizAttempt>("lmsQuizAttempts")
                .Find(filter)
                .SortByDescending(item => item.SubmittedAtUtc)
                .Limit(1000)
                .ToListAsync(cancellationToken);
            return Results.Ok(attempts.Select(ToResponse).ToArray());
        })
            .WithName("ListQuizAttempts")
            .WithSummary("List quiz results for the current student, assigned teacher, or school administrator.")
            .Produces<IReadOnlyList<QuizAttemptResponse>>()
            .Produces(StatusCodes.Status404NotFound);

        return endpoints;
    }

    private static bool ClassMatches(ErpRecord record, string? grade, string? section) =>
        record.Fields.TryGetValue("grade", out var recordGrade) &&
        record.Fields.TryGetValue("section", out var recordSection) &&
        string.Equals(recordGrade, grade, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(recordSection, section, StringComparison.OrdinalIgnoreCase);

    private static QuizAttemptResponse ToResponse(LmsQuizAttempt attempt) =>
        new(attempt.Id!, attempt.QuizRecordId, attempt.StudentAccountId, attempt.SelectedOption, attempt.IsCorrect,
            new DateTimeOffset(attempt.SubmittedAtUtc, TimeSpan.Zero));
}
