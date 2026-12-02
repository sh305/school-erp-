using System.Security.Cryptography;
using System.Text;
using MongoDB.Driver;

public sealed record LoginAttemptResult(
    LoginResponse? Session,
    bool PendingApproval = false);

public interface IAccountService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<LoginAttemptResult> AttemptLoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<AccountResponse?> GetCurrentAsync(string token, CancellationToken cancellationToken);
    Task<IReadOnlyList<AccountResponse>> ListAsync(CancellationToken cancellationToken);
    Task<bool> LogoutAsync(string token, CancellationToken cancellationToken);
    Task<(AccountResponse? Account, bool Conflict)> CreateAsync(
        CreateAccountRequest request,
        CancellationToken cancellationToken,
        bool isActive = true);
    Task EnsureBootstrapAdminAsync(string username, string password, CancellationToken cancellationToken);
}

public sealed class AccountService(IMongoDatabase database) : IAccountService
{
    private const int PasswordIterations = 210_000;
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(12);
    private readonly IMongoCollection<AuthAccount> _accounts = database.GetCollection<AuthAccount>("accounts");
    private readonly IMongoCollection<AuthSession> _sessions = database.GetCollection<AuthSession>("authSessions");

    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken) =>
        (await AttemptLoginAsync(request, cancellationToken)).Session;

    public async Task<LoginAttemptResult> AttemptLoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var normalizedUsername = NormalizeUsername(request.Username);
        var account = await _accounts.Find(item => item.NormalizedUsername == normalizedUsername)
            .FirstOrDefaultAsync(cancellationToken);
        if (account is null || !VerifyPassword(request.Password, account.PasswordHash))
        {
            return new LoginAttemptResult(null);
        }

        if (!account.IsActive)
        {
            return new LoginAttemptResult(null, PendingApproval: true);
        }

        if (request.ExpectedRole == "Administrator" &&
            string.Equals(account.Role, "Student", StringComparison.Ordinal))
        {
            return new LoginAttemptResult(null);
        }
        if (request.ExpectedRole is not (null or "Administrator") &&
            !string.Equals(request.ExpectedRole, account.Role, StringComparison.Ordinal))
        {
            return new LoginAttemptResult(null);
        }

        var rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        var expiresAt = DateTime.UtcNow.Add(SessionLifetime);
        await _sessions.InsertOneAsync(
            new AuthSession
            {
                TokenHash = HashToken(rawToken),
                AccountId = account.Id!,
                ExpiresAtUtc = expiresAt
            },
            cancellationToken: cancellationToken);

        return new LoginAttemptResult(new LoginResponse(rawToken, new DateTimeOffset(expiresAt, TimeSpan.Zero), ToResponse(account)));
    }

    public async Task<AccountResponse?> GetCurrentAsync(string token, CancellationToken cancellationToken)
    {
        var session = await _sessions.Find(item => item.TokenHash == HashToken(token))
            .FirstOrDefaultAsync(cancellationToken);
        if (session is null || session.ExpiresAtUtc <= DateTime.UtcNow)
        {
            return null;
        }

        var account = await _accounts.Find(item => item.Id == session.AccountId)
            .FirstOrDefaultAsync(cancellationToken);
        return account is { IsActive: true } ? ToResponse(account) : null;
    }

    public async Task<IReadOnlyList<AccountResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var accounts = await _accounts.Find(item => true)
            .SortBy(item => item.DisplayName)
            .Limit(500)
            .ToListAsync(cancellationToken);
        return accounts.Select(ToResponse).ToArray();
    }

    public async Task<bool> LogoutAsync(string token, CancellationToken cancellationToken)
    {
        var result = await _sessions.DeleteOneAsync(
            item => item.TokenHash == HashToken(token),
            cancellationToken);
        return result.DeletedCount > 0;
    }

    public async Task<(AccountResponse? Account, bool Conflict)> CreateAsync(
        CreateAccountRequest request,
        CancellationToken cancellationToken,
        bool isActive = true)
    {
        var username = NormalizeUsername(request.Username);
        if (await _accounts.Find(item => item.NormalizedUsername == username).AnyAsync(cancellationToken))
        {
            return (null, true);
        }

        var account = new AuthAccount
        {
            Username = request.Username.Trim(),
            NormalizedUsername = username,
            DisplayName = request.DisplayName.Trim(),
            Role = request.Role,
            PasswordHash = HashPassword(request.Password),
            Grade = NormalizeOptional(request.Grade),
            Section = NormalizeOptional(request.Section),
            BranchCode = NormalizeBranch(request.BranchCode),
            IsActive = isActive
        };
        try
        {
            await _accounts.InsertOneAsync(account, cancellationToken: cancellationToken);
        }
        catch (MongoWriteException exception) when (exception.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            return (null, true);
        }
        return (ToResponse(account), false);
    }

    public async Task EnsureBootstrapAdminAsync(
        string username,
        string password,
        CancellationToken cancellationToken)
    {
        var normalizedUsername = NormalizeUsername(username);
        if (await _accounts.Find(item => item.NormalizedUsername == normalizedUsername).AnyAsync(cancellationToken))
        {
            return;
        }

        var account = new AuthAccount
        {
            Username = username.Trim(),
            NormalizedUsername = normalizedUsername,
            DisplayName = "School Administrator",
            Role = "SuperAdmin",
            PasswordHash = HashPassword(password)
        };
        await _accounts.InsertOneAsync(account, cancellationToken: cancellationToken);
    }

    public static bool IsValidPassword(string? password) =>
        !string.IsNullOrEmpty(password) &&
        password.Length >= 12 &&
        password.Any(char.IsLetter) &&
        password.Any(char.IsDigit);

    public static string NormalizeUsername(string username) => username.Trim().ToUpperInvariant();

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? NormalizeBranch(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var trimmed = value.Trim().ToUpperInvariant();
        return trimmed is "ALL" or "SCHOOL" ? null : trimmed;
    }

    private static AccountResponse ToResponse(AuthAccount account) =>
        new(account.Id!, account.Username, account.DisplayName, account.Role, account.Grade, account.Section, account.BranchCode, account.IsActive);

    private static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            PasswordIterations,
            HashAlgorithmName.SHA256,
            32);
        return $"pbkdf2-sha256${PasswordIterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string password, string encodedHash)
    {
        var parts = encodedHash.Split('$');
        if (parts.Length != 4 ||
            parts[0] != "pbkdf2-sha256" ||
            !int.TryParse(parts[1], out var iterations))
        {
            return false;
        }

        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
