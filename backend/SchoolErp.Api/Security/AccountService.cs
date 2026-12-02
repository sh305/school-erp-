using System.Security.Cryptography;
using System.Text;
using MongoDB.Driver;

public sealed record LoginAttemptResult(
    LoginResponse? Session,
    bool PendingApproval = false,
    bool Deactivated = false);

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
    Task<(AccountResponse? Account, string? Error, int StatusCode)> UpdateAsync(
        string accountId,
        string username,
        string displayName,
        string role,
        string? password,
        string? grade,
        string? section,
        CancellationToken cancellationToken);
    Task<(AccountResponse? Account, string? Error, int StatusCode)> SetDeactivatedAsync(
        string accountId,
        bool isDeactivated,
        CancellationToken cancellationToken);
    Task<(RevealPasswordResponse? Reveal, string? Error, int StatusCode)> RevealPasswordAsync(
        string accountId,
        string viewerUsername,
        CancellationToken cancellationToken);
    Task EnsureBootstrapAdminAsync(string username, string password, CancellationToken cancellationToken);
}

public sealed class AccountService(IMongoDatabase database, IConfiguration configuration) : IAccountService
{
    private const int PasswordIterations = 210_000;
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(12);
    private readonly IMongoCollection<AuthAccount> _accounts = database.GetCollection<AuthAccount>("accounts");
    private readonly IMongoCollection<AuthSession> _sessions = database.GetCollection<AuthSession>("authSessions");
    private readonly IMongoCollection<ErpRecord> _erpRecords = database.GetCollection<ErpRecord>("erpRecords");
    private readonly IMongoCollection<TeacherProfile> _profiles = database.GetCollection<TeacherProfile>("teacherProfiles");
    private readonly IMongoCollection<SchoolNotification> _notifications = database.GetCollection<SchoolNotification>("schoolNotifications");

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

        if (account.IsDeactivated)
        {
            return new LoginAttemptResult(null, Deactivated: true);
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
        return account is { IsActive: true, IsDeactivated: false } ? ToResponse(account) : null;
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
            EncryptedPassword = EncryptPassword(request.Password),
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

    public async Task<(AccountResponse? Account, string? Error, int StatusCode)> UpdateAsync(
        string accountId,
        string username,
        string displayName,
        string role,
        string? password,
        string? grade,
        string? section,
        CancellationToken cancellationToken)
    {
        var existing = await _accounts.Find(item => item.Id == accountId).FirstOrDefaultAsync(cancellationToken);
        if (existing is null)
        {
            return (null, "User account not found.", StatusCodes.Status404NotFound);
        }

        var normalizedUsername = NormalizeUsername(username);
        var conflict = await _accounts.Find(item => item.NormalizedUsername == normalizedUsername && item.Id != accountId)
            .AnyAsync(cancellationToken);
        if (conflict)
        {
            return (null, "That username is already in use.", StatusCodes.Status409Conflict);
        }

        var updates = new List<UpdateDefinition<AuthAccount>>
        {
            Builders<AuthAccount>.Update.Set(item => item.Username, username.Trim()),
            Builders<AuthAccount>.Update.Set(item => item.NormalizedUsername, normalizedUsername),
            Builders<AuthAccount>.Update.Set(item => item.DisplayName, displayName.Trim()),
            Builders<AuthAccount>.Update.Set(item => item.Role, role),
            Builders<AuthAccount>.Update.Set(item => item.Grade, NormalizeOptional(grade)),
            Builders<AuthAccount>.Update.Set(item => item.Section, NormalizeOptional(section)),
        };

        if (!string.IsNullOrEmpty(password))
        {
            if (!IsValidPassword(password))
            {
                return (null, "Password must be at least 12 characters and contain both letters and numbers.", StatusCodes.Status400BadRequest);
            }
            updates.Add(Builders<AuthAccount>.Update.Set(item => item.PasswordHash, HashPassword(password)));
            updates.Add(Builders<AuthAccount>.Update.Set(item => item.EncryptedPassword, EncryptPassword(password)));
        }

        var updated = await _accounts.FindOneAndUpdateAsync(
            item => item.Id == accountId,
            Builders<AuthAccount>.Update.Combine(updates),
            new FindOneAndUpdateOptions<AuthAccount> { ReturnDocument = ReturnDocument.After },
            cancellationToken);

        return updated is null
            ? (null, "User account not found.", StatusCodes.Status404NotFound)
            : (ToResponse(updated), null, StatusCodes.Status200OK);
    }

    public async Task<(AccountResponse? Account, string? Error, int StatusCode)> SetDeactivatedAsync(
        string accountId,
        bool isDeactivated,
        CancellationToken cancellationToken)
    {
        var existing = await _accounts.Find(item => item.Id == accountId).FirstOrDefaultAsync(cancellationToken);
        if (existing is null)
        {
            return (null, "User account not found.", StatusCodes.Status404NotFound);
        }
        if (string.Equals(existing.Role, "SuperAdmin", StringComparison.Ordinal))
        {
            return (null, "Built-in SuperAdmin account cannot be deactivated.", StatusCodes.Status400BadRequest);
        }

        var updated = await _accounts.FindOneAndUpdateAsync(
            item => item.Id == accountId,
            Builders<AuthAccount>.Update.Set(item => item.IsDeactivated, isDeactivated),
            new FindOneAndUpdateOptions<AuthAccount> { ReturnDocument = ReturnDocument.After },
            cancellationToken);

        if (isDeactivated)
        {
            await _sessions.DeleteManyAsync(item => item.AccountId == accountId, cancellationToken);
            await _notifications.UpdateManyAsync(
                item => item.Type == "TeacherProfileSubmitted" && item.RelatedId == accountId && !item.IsRead,
                Builders<SchoolNotification>.Update.Set(item => item.IsRead, true),
                cancellationToken: cancellationToken);
        }
        else if (updated is not null)
        {
            var pendingProfile = await _profiles
                .Find(item => item.AccountId == accountId && item.Status == "Pending")
                .FirstOrDefaultAsync(cancellationToken);
            if (pendingProfile is not null)
            {
                var pendingTotal = await HrmsService.CountActivePendingApprovalsAsync(database, cancellationToken);
                await _notifications.InsertOneAsync(
                    new SchoolNotification
                    {
                        Type = "TeacherProfileSubmitted",
                        Message = $"{pendingProfile.Name} ({updated.Role}) is waiting for approval ({pendingTotal} pending).",
                        RelatedId = accountId,
                        CreatedAtUtc = DateTime.UtcNow
                    },
                    cancellationToken: cancellationToken);
            }
        }

        return updated is null
            ? (null, "User account not found.", StatusCodes.Status404NotFound)
            : (ToResponse(updated), null, StatusCodes.Status200OK);
    }

    public async Task<(RevealPasswordResponse? Reveal, string? Error, int StatusCode)> RevealPasswordAsync(
        string accountId,
        string viewerUsername,
        CancellationToken cancellationToken)
    {
        var account = await _accounts.Find(item => item.Id == accountId).FirstOrDefaultAsync(cancellationToken);
        if (account is null)
        {
            return (null, "User account not found.", StatusCodes.Status404NotFound);
        }

        var password = DecryptPassword(account.EncryptedPassword);
        if (string.IsNullOrEmpty(password))
        {
            return (null, "Password reveal is not available for this account yet. Edit the user and save a new password.", StatusCodes.Status404NotFound);
        }

        var now = DateTime.UtcNow;
        await _erpRecords.InsertOneAsync(
            new ErpRecord
            {
                ModuleId = "security-audit-logs",
                BranchCode = account.BranchCode ?? string.Empty,
                Title = $"Password viewed for @{account.Username}",
                Status = "Recorded",
                Fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["timestamp"] = now.ToString("yyyy-MM-dd HH:mm:ss 'UTC'"),
                    ["userName"] = viewerUsername,
                    ["eventType"] = "Password View",
                    ["branchIp"] = account.BranchCode ?? "ALL",
                    ["status"] = "Recorded",
                    ["details"] = $"Administrator viewed password of @{account.Username}."
                },
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            },
            cancellationToken: cancellationToken);

        return (new RevealPasswordResponse(account.Username, password), null, StatusCodes.Status200OK);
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
        new(account.Id!, account.Username, account.DisplayName, account.Role, account.Grade, account.Section, account.BranchCode, account.IsActive, account.IsDeactivated);

    private byte[] DeriveVaultKey()
    {
        var secret = configuration["SchoolErp:PasswordVaultKey"]
                     ?? configuration["BootstrapAdmin:Password"]
                     ?? configuration["Mongo:ConnectionString"]
                     ?? "school-erp-default-vault-seed";
        return SHA256.HashData(Encoding.UTF8.GetBytes($"SchoolErpVault::{secret}"));
    }

    private string EncryptPassword(string password)
    {
        var key = DeriveVaultKey();
        var nonce = RandomNumberGenerator.GetBytes(12);
        var plaintext = Encoding.UTF8.GetBytes(password);
        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[16];
        using var aes = new AesGcm(key, 16);
        aes.Encrypt(nonce, plaintext, ciphertext, tag);
        return $"aesgcm${Convert.ToBase64String(nonce)}${Convert.ToBase64String(tag)}${Convert.ToBase64String(ciphertext)}";
    }

    private string? DecryptPassword(string? encoded)
    {
        if (string.IsNullOrWhiteSpace(encoded)) return null;
        var parts = encoded.Split('$');
        if (parts.Length != 4 || parts[0] != "aesgcm") return null;
        try
        {
            var nonce = Convert.FromBase64String(parts[1]);
            var tag = Convert.FromBase64String(parts[2]);
            var ciphertext = Convert.FromBase64String(parts[3]);
            var plaintext = new byte[ciphertext.Length];
            using var aes = new AesGcm(DeriveVaultKey(), 16);
            aes.Decrypt(nonce, ciphertext, tag, plaintext);
            return Encoding.UTF8.GetString(plaintext);
        }
        catch
        {
            return null;
        }
    }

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
