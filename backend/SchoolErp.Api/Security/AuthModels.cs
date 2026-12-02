using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

/// <summary>Credentials used to sign in to the school ERP.</summary>
public sealed record LoginRequest(string Username, string Password, string? ExpectedRole = null);

/// <summary>Credentials and school scope for a new staff or student account.</summary>
public sealed record CreateAccountRequest(
    string Username,
    string Password,
    string DisplayName,
    string Role,
    string? Grade,
    string? Section,
    string? BranchCode = null);

/// <summary>Authenticated user information and its opaque bearer token.</summary>
public sealed record LoginResponse(string AccessToken, DateTimeOffset ExpiresAt, AccountResponse User);

/// <summary>Safe account fields returned to API clients.</summary>
public sealed record AccountResponse(
    string Id,
    string Username,
    string DisplayName,
    string Role,
    string? Grade,
    string? Section,
    string? BranchCode = null,
    bool IsActive = true);

/// <summary>Account fields stored in MongoDB; the password is stored only as a salted hash.</summary>
public sealed class AuthAccount
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public required string Username { get; set; }
    public required string NormalizedUsername { get; set; }
    public required string DisplayName { get; set; }
    public required string Role { get; set; }
    public required string PasswordHash { get; set; }
    public string? Grade { get; set; }
    public string? Section { get; set; }
    public string? BranchCode { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

/// <summary>Server-side record for a revocable bearer session.</summary>
public sealed class AuthSession
{
    [BsonId]
    public required string TokenHash { get; set; }

    public required string AccountId { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
}
