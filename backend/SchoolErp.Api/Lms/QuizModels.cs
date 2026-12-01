using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

/// <summary>Selected option submitted by a student for an LMS quiz.</summary>
public sealed record QuizAttemptRequest(string SelectedOption);

/// <summary>Saved quiz answer and whether it matched the teacher's answer.</summary>
public sealed record QuizAttemptResponse(
    string Id,
    string QuizRecordId,
    string StudentAccountId,
    string SelectedOption,
    bool IsCorrect,
    DateTimeOffset SubmittedAt);

/// <summary>Quiz attempt persisted for a student account.</summary>
public sealed class LmsQuizAttempt
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public required string QuizRecordId { get; set; }
    public required string StudentAccountId { get; set; }
    public required string SelectedOption { get; set; }
    public bool IsCorrect { get; set; }
    public DateTime SubmittedAtUtc { get; set; }
}
