using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using MongoDB.Driver.GridFS;

public sealed record HrmsResult<T>(T? Value, int StatusCode, string? Message = null);

public interface IHrmsService
{
    Task<GeofenceResponse?> GetGeofenceAsync(CancellationToken cancellationToken, string? branchCode = null);
    Task<IReadOnlyList<GeofenceResponse>> GetGeofencesAsync(CancellationToken cancellationToken);
    Task<GeofenceResponse> SaveGeofenceAsync(GeofenceRequest request, CancellationToken cancellationToken);
    Task<AttendancePolicyResponse> GetPolicyAsync(CancellationToken cancellationToken);
    Task<AttendancePolicyResponse?> SavePolicyAsync(AttendancePolicyRequest request, CancellationToken cancellationToken);
    Task<TeacherProfileResponse?> GetProfileAsync(string accountId, CancellationToken cancellationToken);
    Task<IReadOnlyList<TeacherProfileResponse>> GetPendingProfilesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<TeacherProfileResponse>> GetAllProfilesAsync(string? branchCode, CancellationToken cancellationToken);
    Task<HrmsResult<TeacherProfileResponse>> SubmitProfileAsync(
        string accountId,
        string name,
        string fatherName,
        string motherName,
        string gender,
        string email,
        string address,
        string idProofType,
        string idProofNumber,
        IFormFile photo,
        IFormFile idProof,
        string? branchCode,
        CancellationToken cancellationToken);
    Task<HrmsResult<TeacherProfileResponse>> CreateStaffProfileAsync(
        string username,
        string password,
        string role,
        string? grade,
        string? section,
        string name,
        string fatherName,
        string motherName,
        string gender,
        string email,
        string address,
        string idProofType,
        string idProofNumber,
        IFormFile photo,
        IFormFile idProof,
        string? branchCode,
        CancellationToken cancellationToken);
    Task<HrmsResult<TeacherProfileResponse>> UpdateStaffProfileAsync(
        string accountId,
        string username,
        string? password,
        string role,
        string? grade,
        string? section,
        string name,
        string fatherName,
        string motherName,
        string gender,
        string email,
        string address,
        string idProofType,
        string idProofNumber,
        IFormFile? photo,
        IFormFile? idProof,
        CancellationToken cancellationToken,
        string? branchCode = null);
    Task<TeacherProfileResponse?> ReviewProfileAsync(
        string accountId,
        string reviewerId,
        ReviewDecisionRequest request,
        CancellationToken cancellationToken);
    Task<HrmsFile?> GetProfileFileAsync(
        string fileId,
        string requesterId,
        bool isAdministrator,
        CancellationToken cancellationToken);
    Task<HrmsResult<AttendanceResponse>> CheckInAsync(
        string accountId,
        string teacherName,
        double latitude,
        double longitude,
        IFormFile photo,
        CancellationToken cancellationToken,
        string? branchCode = null);
    Task<HrmsResult<AttendanceResponse>> CheckOutAsync(
        string accountId,
        double latitude,
        double longitude,
        CancellationToken cancellationToken,
        string? branchCode = null);
    Task<IReadOnlyList<AttendanceResponse>> GetAttendanceAsync(
        string? accountId,
        string? fromDate,
        string? toDate,
        CancellationToken cancellationToken);
    Task<PagedAttendanceResponse> GetAttendanceHistoryAsync(
        string? accountId,
        string? fromDate,
        string? toDate,
        int page,
        int pageSize,
        string? branchCode,
        CancellationToken cancellationToken);
    Task<HrmsDashboardResponse> GetDashboardAsync(
        string? branchCode,
        CancellationToken cancellationToken);
    Task<HrmsResult<LeaveResponse>> CreateLeaveAsync(
        string accountId,
        string teacherName,
        CreateLeaveRequest request,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<LeaveResponse>> GetLeavesAsync(string? accountId, CancellationToken cancellationToken);
    Task<LeaveResponse?> ReviewLeaveAsync(
        string leaveId,
        ReviewDecisionRequest request,
        CancellationToken cancellationToken);
    Task<HrmsResult<DoubtResponse>> CreateDoubtAsync(
        string accountId,
        string studentName,
        string grade,
        string section,
        CreateDoubtRequest request,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<DoubtResponse>> GetDoubtsAsync(
        string? studentAccountId,
        string? grade,
        string? section,
        CancellationToken cancellationToken);
    Task<DoubtResponse?> ReplyToDoubtAsync(
        string doubtId,
        string teacherAccountId,
        string? grade,
        string? section,
        ReplyDoubtRequest request,
        CancellationToken cancellationToken);
    Task<PayrollSummaryResponse?> GetPayrollSummaryAsync(
        string month,
        string accountId,
        decimal monthlySalary,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<SchoolNotificationResponse>> GetNotificationsAsync(CancellationToken cancellationToken);
    Task<bool> MarkNotificationReadAsync(string notificationId, CancellationToken cancellationToken);
}

public sealed class HrmsService(IMongoDatabase database, IAccountService accountService) : IHrmsService
{
    private const long MaximumDocumentBytes = 10 * 1024 * 1024;
    private static readonly TimeSpan IndiaOffset = TimeSpan.FromMinutes(330);
    private readonly IMongoCollection<SchoolGeofence> _geofences = database.GetCollection<SchoolGeofence>("schoolGeofences");
    private readonly IMongoCollection<SchoolAttendancePolicy> _policies = database.GetCollection<SchoolAttendancePolicy>("schoolAttendancePolicies");
    private readonly IMongoCollection<TeacherProfile> _profiles = database.GetCollection<TeacherProfile>("teacherProfiles");
    private readonly IMongoCollection<TeacherAttendance> _attendance = database.GetCollection<TeacherAttendance>("teacherAttendance");
    private readonly IMongoCollection<TeacherLeave> _leaves = database.GetCollection<TeacherLeave>("teacherLeaves");
    private readonly IMongoCollection<StudentDoubt> _doubts = database.GetCollection<StudentDoubt>("studentDoubts");
    private readonly IMongoCollection<SchoolNotification> _notifications = database.GetCollection<SchoolNotification>("schoolNotifications");
    private readonly IMongoCollection<AuthAccount> _accounts = database.GetCollection<AuthAccount>("accounts");
    private readonly GridFSBucket _documents = new(database, new GridFSBucketOptions { BucketName = "teacherDocuments" });
    private readonly GridFSBucket _attendancePhotos = new(database, new GridFSBucketOptions { BucketName = "attendancePhotos" });

    private static (string FenceId, string BranchCode) NormalizeFenceKey(string? branchCode)
    {
        if (string.IsNullOrWhiteSpace(branchCode))
        {
            return ("school", "school");
        }
        var normalized = branchCode.Trim().ToUpperInvariant();
        return normalized is "ALL" or "SCHOOL"
            ? ("school", "school")
            : ($"branch:{normalized}", normalized);
    }

    public async Task<GeofenceResponse?> GetGeofenceAsync(CancellationToken cancellationToken, string? branchCode = null)
    {
        var (fenceId, _) = NormalizeFenceKey(branchCode);
        var geofence = await _geofences.Find(item => item.Id == fenceId).FirstOrDefaultAsync(cancellationToken);
        return geofence is null ? null : ToResponse(geofence);
    }

    public async Task<IReadOnlyList<GeofenceResponse>> GetGeofencesAsync(CancellationToken cancellationToken)
    {
        var geofences = await _geofences.Find(FilterDefinition<SchoolGeofence>.Empty)
            .SortBy(item => item.BranchCode)
            .Limit(200)
            .ToListAsync(cancellationToken);
        return geofences.Select(ToResponse).ToArray();
    }

    public async Task<GeofenceResponse> SaveGeofenceAsync(GeofenceRequest request, CancellationToken cancellationToken)
    {
        var (fenceId, normalizedBranch) = NormalizeFenceKey(request.BranchCode);
        var geofence = new SchoolGeofence
        {
            Id = fenceId,
            BranchCode = normalizedBranch,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            RadiusMeters = request.RadiusMeters,
            Enabled = true,
            UpdatedAtUtc = DateTime.UtcNow
        };
        await _geofences.ReplaceOneAsync(
            item => item.Id == fenceId,
            geofence,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
        return ToResponse(geofence);
    }

    public async Task<AttendancePolicyResponse> GetPolicyAsync(CancellationToken cancellationToken)
    {
        var policy = await _policies.Find(item => item.Id == "school").FirstOrDefaultAsync(cancellationToken);
        return new AttendancePolicyResponse(policy?.SchoolStartTime ?? "08:00", policy?.GraceMinutes ?? 10);
    }

    public async Task<AttendancePolicyResponse?> SavePolicyAsync(
        AttendancePolicyRequest request,
        CancellationToken cancellationToken)
    {
        if (!TimeOnly.TryParseExact(request.SchoolStartTime, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _) ||
            request.GraceMinutes is < 0 or > 180)
        {
            return null;
        }
        var policy = new SchoolAttendancePolicy
        {
            SchoolStartTime = request.SchoolStartTime,
            GraceMinutes = request.GraceMinutes
        };
        await _policies.ReplaceOneAsync(
            item => item.Id == "school",
            policy,
            new ReplaceOptions { IsUpsert = true },
            cancellationToken);
        return new AttendancePolicyResponse(policy.SchoolStartTime, policy.GraceMinutes);
    }

    public async Task<TeacherProfileResponse?> GetProfileAsync(string accountId, CancellationToken cancellationToken)
    {
        var profile = await _profiles.Find(item => item.AccountId == accountId).FirstOrDefaultAsync(cancellationToken);
        return profile is null ? null : ToResponse(profile);
    }

    public static async Task<int> CountActivePendingApprovalsAsync(
        IMongoDatabase database,
        CancellationToken cancellationToken)
    {
        var deactivatedIds = (await database.GetCollection<AuthAccount>("accounts")
                .Find(a => a.IsDeactivated)
                .Project(a => a.Id)
                .ToListAsync(cancellationToken))
            .Where(id => !string.IsNullOrEmpty(id))
            .ToHashSet(StringComparer.Ordinal);

        var pendingProfiles = await database.GetCollection<TeacherProfile>("teacherProfiles")
            .Find(item => item.Status == "Pending")
            .Project(item => item.AccountId)
            .ToListAsync(cancellationToken);

        return pendingProfiles.Count(accountId => !deactivatedIds.Contains(accountId));
    }

    public async Task<IReadOnlyList<TeacherProfileResponse>> GetPendingProfilesAsync(CancellationToken cancellationToken)
    {
        var profiles = await _profiles.Find(item => item.Status == "Pending")
            .SortByDescending(item => item.SubmittedAtUtc)
            .Limit(300)
            .ToListAsync(cancellationToken);

        if (profiles.Count == 0)
        {
            return [];
        }

        var accountIds = profiles.Select(p => p.AccountId).Distinct().ToArray();
        var deactivatedIds = (await _accounts.Find(
                Builders<AuthAccount>.Filter.And(
                    Builders<AuthAccount>.Filter.In(a => a.Id, accountIds),
                    Builders<AuthAccount>.Filter.Eq(a => a.IsDeactivated, true)))
                .Project(a => a.Id)
                .ToListAsync(cancellationToken))
            .Where(id => !string.IsNullOrEmpty(id))
            .ToHashSet(StringComparer.Ordinal);

        return profiles
            .Where(profile => !deactivatedIds.Contains(profile.AccountId))
            .Select(profile => ToResponse(profile))
            .ToArray();
    }

    public async Task<IReadOnlyList<TeacherProfileResponse>> GetAllProfilesAsync(
        string? branchCode,
        CancellationToken cancellationToken)
    {
        var filter = Builders<TeacherProfile>.Filter.Empty;
        var normalizedBranch = string.IsNullOrWhiteSpace(branchCode) ||
                               branchCode.Trim().Equals("ALL", StringComparison.OrdinalIgnoreCase)
            ? null
            : branchCode.Trim().ToUpperInvariant();
        if (normalizedBranch is not null)
        {
            filter = Builders<TeacherProfile>.Filter.Or(
                Builders<TeacherProfile>.Filter.Eq(item => item.BranchCode, normalizedBranch),
                Builders<TeacherProfile>.Filter.Eq(item => item.BranchCode, null),
                Builders<TeacherProfile>.Filter.Eq(item => item.BranchCode, string.Empty));
        }

        var profiles = await _profiles.Find(filter)
            .SortByDescending(item => item.SubmittedAtUtc)
            .Limit(300)
            .ToListAsync(cancellationToken);

        var accountIds = profiles.Select(p => p.AccountId).Distinct().ToArray();
        var accountMap = accountIds.Length == 0
            ? new Dictionary<string, AuthAccount>()
            : (await _accounts.Find(Builders<AuthAccount>.Filter.In(a => a.Id, accountIds))
                .ToListAsync(cancellationToken))
                .Where(a => a.Id is not null)
                .ToDictionary(a => a.Id!);

        return profiles.Select(profile =>
        {
            accountMap.TryGetValue(profile.AccountId, out var acc);
            return ToResponse(profile, acc);
        }).ToArray();
    }

    public Task<HrmsResult<TeacherProfileResponse>> SubmitProfileAsync(
        string accountId,
        string name,
        string fatherName,
        string motherName,
        string gender,
        string email,
        string address,
        string idProofType,
        string idProofNumber,
        IFormFile photo,
        IFormFile idProof,
        string? branchCode,
        CancellationToken cancellationToken) =>
        SavePendingProfileAsync(
            accountId,
            null,
            null,
            name,
            fatherName,
            motherName,
            gender,
            email,
            address,
            idProofType,
            idProofNumber,
            photo,
            idProof,
            branchCode,
            blockIfAlreadyPending: true,
            cancellationToken);

    public async Task<HrmsResult<TeacherProfileResponse>> CreateStaffProfileAsync(
        string username,
        string password,
        string role,
        string? grade,
        string? section,
        string name,
        string fatherName,
        string motherName,
        string gender,
        string email,
        string address,
        string idProofType,
        string idProofNumber,
        IFormFile photo,
        IFormFile idProof,
        string? branchCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(username) || username.Trim().Length > 80)
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status400BadRequest,
                "Provide a valid login username (up to 80 characters).");
        }
        if (!AccountService.IsValidPassword(password))
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status400BadRequest,
                "Password must be at least 12 characters and contain both letters and numbers.");
        }
        var canonicalRole = AuthEndpoints.AllowedSchoolRoles
            .FirstOrDefault(r => r.Equals(role?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (canonicalRole is null)
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status400BadRequest,
                "Select a valid Role (Principal, Teacher, Accountant, Librarian, Student, HRMS, LMS, or Transport).");
        }

        if (!ValidateProfileInputs(name, fatherName, motherName, gender, email, address, idProofType, idProofNumber, photo, idProof, out var validationError))
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status400BadRequest, validationError);
        }

        var normalizedBranch = string.IsNullOrWhiteSpace(branchCode) ||
                               branchCode.Trim().Equals("ALL", StringComparison.OrdinalIgnoreCase)
            ? null
            : branchCode.Trim().ToUpperInvariant();

        var (createdAccount, conflict) = await accountService.CreateAsync(
            new CreateAccountRequest(username.Trim(), password, name.Trim(), canonicalRole, grade, section, normalizedBranch),
            cancellationToken,
            isActive: false);
        if (conflict || createdAccount is null)
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status409Conflict,
                "That username is already in use. Choose another username.");
        }

        var result = await SavePendingProfileAsync(
            createdAccount.Id,
            createdAccount.Username,
            createdAccount.Role,
            name,
            fatherName,
            motherName,
            gender,
            email,
            address,
            idProofType,
            idProofNumber,
            photo,
            idProof,
            branchCode,
            blockIfAlreadyPending: false,
            cancellationToken);

        if (result.Value is null)
        {
            await _accounts.DeleteOneAsync(item => item.Id == createdAccount.Id, CancellationToken.None);
        }
        return result;
    }

    public async Task<HrmsResult<TeacherProfileResponse>> UpdateStaffProfileAsync(
        string accountId,
        string username,
        string? password,
        string role,
        string? grade,
        string? section,
        string name,
        string fatherName,
        string motherName,
        string gender,
        string email,
        string address,
        string idProofType,
        string idProofNumber,
        IFormFile? photo,
        IFormFile? idProof,
        CancellationToken cancellationToken,
        string? branchCode = null)
    {
        if (string.IsNullOrWhiteSpace(username) || username.Trim().Length > 80)
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status400BadRequest,
                "Provide a valid login username (up to 80 characters).");
        }
        var canonicalRole = AuthEndpoints.AllowedSchoolRoles
            .FirstOrDefault(r => r.Equals(role?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (canonicalRole is null)
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status400BadRequest,
                "Select a valid Role (Principal, Teacher, Accountant, Librarian, Student, HRMS, LMS, or Transport).");
        }
        if (canonicalRole == "Student" && (string.IsNullOrWhiteSpace(grade) || string.IsNullOrWhiteSpace(section)))
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status400BadRequest,
                "Student accounts require Grade / Class and Section.");
        }
        if (!ValidateTextInputs(name, fatherName, motherName, gender, email, address, idProofType, idProofNumber, out var textError, out var normalizedGender, out var normalizedProofType))
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status400BadRequest, textError);
        }
        if (photo is not null && !IsAllowedFile(photo, true))
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status400BadRequest,
                "Upload a valid JPEG or PNG photo.");
        }
        if (idProof is not null && !IsAllowedFile(idProof, false))
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status400BadRequest,
                "Upload a valid ID proof (JPEG, PNG, or PDF).");
        }

        var existingProfile = await _profiles.Find(item => item.AccountId == accountId).FirstOrDefaultAsync(cancellationToken);
        if (existingProfile is null)
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status404NotFound, "Staff/user profile not found.");
        }

        var (updatedAccount, accountError, accountStatus) = await accountService.UpdateAsync(
            accountId, username, name, canonicalRole, string.IsNullOrWhiteSpace(password) ? null : password, grade, section, cancellationToken, branchCode);
        if (updatedAccount is null)
        {
            return new HrmsResult<TeacherProfileResponse>(null, accountStatus, accountError ?? "Could not update user account.");
        }

        var oldPhotoId = existingProfile.PhotoFileId;
        var oldProofId = existingProfile.IdProofFileId;
        var newPhotoId = photo is not null ? await StoreFileAsync(photo, "teacher-photo", cancellationToken) : oldPhotoId;
        var newProofId = idProof is not null ? await StoreFileAsync(idProof, "teacher-id-proof", cancellationToken) : oldProofId;

        existingProfile.Name = name.Trim();
        existingProfile.FatherName = fatherName.Trim();
        existingProfile.MotherName = motherName.Trim();
        existingProfile.Gender = normalizedGender;
        existingProfile.Email = email.Trim();
        existingProfile.Address = address.Trim();
        existingProfile.IdProofType = normalizedProofType;
        existingProfile.IdProofNumber = idProofNumber.Trim();
        existingProfile.Username = updatedAccount.Username;
        existingProfile.Role = updatedAccount.Role;
        existingProfile.BranchCode = updatedAccount.BranchCode;
        existingProfile.PhotoFileId = newPhotoId;
        existingProfile.IdProofFileId = newProofId;

        await _profiles.ReplaceOneAsync(item => item.AccountId == accountId, existingProfile, cancellationToken: cancellationToken);

        if (photo is not null && !string.IsNullOrEmpty(oldPhotoId) && oldPhotoId != newPhotoId)
        {
            try { await _documents.DeleteAsync(new ObjectId(oldPhotoId), cancellationToken); } catch { /* ignore */ }
        }
        if (idProof is not null && !string.IsNullOrEmpty(oldProofId) && oldProofId != newProofId)
        {
            try { await _documents.DeleteAsync(new ObjectId(oldProofId), cancellationToken); } catch { /* ignore */ }
        }

        return new HrmsResult<TeacherProfileResponse>(ToResponse(existingProfile, updatedAccount), StatusCodes.Status200OK);
    }

    private static bool ValidateTextInputs(
        string name,
        string fatherName,
        string motherName,
        string gender,
        string email,
        string address,
        string idProofType,
        string idProofNumber,
        out string error,
        out string normalizedGender,
        out string normalizedProofType)
    {
        var allowedProofTypes = new[] { "Aadhar Card", "PAN Card", "Voter ID", "Driving Licence" };
        var allowedGenders = new[] { "Male", "Female", "Other" };
        normalizedGender = allowedGenders.FirstOrDefault(g => g.Equals(gender?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? string.Empty;
        normalizedProofType = allowedProofTypes.FirstOrDefault(t => t.Equals(idProofType?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? string.Empty;

        if (new[] { name, fatherName, motherName, gender, email, address, idProofType, idProofNumber }.Any(string.IsNullOrWhiteSpace) ||
            name.Length > 120 || fatherName.Length > 120 || motherName.Length > 120 ||
            email.Length > 254 || address.Length > 1000 || idProofNumber.Trim().Length > 60 ||
            string.IsNullOrEmpty(normalizedGender) ||
            string.IsNullOrEmpty(normalizedProofType) ||
            !email.Contains('@', StringComparison.Ordinal))
        {
            error = "Fill all fields (Name, Father Name, Mother Name, Gender, Address, Email, ID Proof type & number).";
            return false;
        }
        error = string.Empty;
        return true;
    }

    private static bool ValidateProfileInputs(
        string name,
        string fatherName,
        string motherName,
        string gender,
        string email,
        string address,
        string idProofType,
        string idProofNumber,
        IFormFile photo,
        IFormFile idProof,
        out string error)
    {
        if (!ValidateTextInputs(name, fatherName, motherName, gender, email, address, idProofType, idProofNumber, out error, out _, out _) ||
            !IsAllowedFile(photo, true) ||
            !IsAllowedFile(idProof, false))
        {
            error = "Fill all fields (Name, Father Name, Mother Name, Gender, Address, Email, ID Proof type & number) and upload a photo (JPEG/PNG) plus ID proof (image/PDF).";
            return false;
        }
        error = string.Empty;
        return true;
    }

    private async Task<HrmsResult<TeacherProfileResponse>> SavePendingProfileAsync(
        string accountId,
        string? username,
        string? role,
        string name,
        string fatherName,
        string motherName,
        string gender,
        string email,
        string address,
        string idProofType,
        string idProofNumber,
        IFormFile photo,
        IFormFile idProof,
        string? branchCode,
        bool blockIfAlreadyPending,
        CancellationToken cancellationToken)
    {
        var allowedProofTypes = new[] { "Aadhar Card", "PAN Card", "Voter ID", "Driving Licence" };
        var allowedGenders = new[] { "Male", "Female", "Other" };
        if (!ValidateProfileInputs(name, fatherName, motherName, gender, email, address, idProofType, idProofNumber, photo, idProof, out var validationError))
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status400BadRequest, validationError);
        }

        var existing = await _profiles.Find(item => item.AccountId == accountId).FirstOrDefaultAsync(cancellationToken);
        if (blockIfAlreadyPending && existing?.Status == "Pending")
        {
            return new HrmsResult<TeacherProfileResponse>(null, StatusCodes.Status409Conflict,
                "Your profile is already waiting for principal review.");
        }

        var resolvedAccount = await _accounts.Find(item => item.Id == accountId).FirstOrDefaultAsync(cancellationToken);
        var resolvedUsername = username ?? resolvedAccount?.Username;
        var resolvedRole = role ?? resolvedAccount?.Role;

        var normalizedBranch = string.IsNullOrWhiteSpace(branchCode) ||
                               branchCode.Trim().Equals("ALL", StringComparison.OrdinalIgnoreCase)
            ? null
            : branchCode.Trim().ToUpperInvariant();

        var photoId = await StoreFileAsync(photo, "teacher-photo", cancellationToken);
        string? proofId = null;
        var profileSaved = false;
        try
        {
            proofId = await StoreFileAsync(idProof, "teacher-id-proof", cancellationToken);
            var profile = new TeacherProfile
            {
                AccountId = accountId,
                Name = name.Trim(),
                FatherName = fatherName.Trim(),
                MotherName = motherName.Trim(),
                Gender = allowedGenders.First(g => g.Equals(gender.Trim(), StringComparison.OrdinalIgnoreCase)),
                Email = email.Trim(),
                Address = address.Trim(),
                IdProofType = allowedProofTypes.First(t => t.Equals(idProofType.Trim(), StringComparison.OrdinalIgnoreCase)),
                IdProofNumber = idProofNumber.Trim(),
                Username = resolvedUsername,
                Role = resolvedRole,
                BranchCode = normalizedBranch,
                Status = "Pending",
                PhotoFileId = photoId,
                IdProofFileId = proofId,
                SubmittedAtUtc = DateTime.UtcNow
            };
            await _profiles.ReplaceOneAsync(
                item => item.AccountId == accountId,
                profile,
                new ReplaceOptions { IsUpsert = true },
                cancellationToken);
            profileSaved = true;
            var pendingTotal = await CountActivePendingApprovalsAsync(database, cancellationToken);
            await AddNotificationAsync(
                "TeacherProfileSubmitted",
                $"{profile.Name} ({resolvedRole ?? "Staff"}) is waiting for approval ({pendingTotal} pending).",
                accountId,
                cancellationToken);
            return new HrmsResult<TeacherProfileResponse>(ToResponse(profile), StatusCodes.Status201Created);
        }
        finally
        {
            if (!profileSaved)
            {
                await _documents.DeleteAsync(new ObjectId(photoId), CancellationToken.None);
                if (proofId is not null)
                {
                    await _documents.DeleteAsync(new ObjectId(proofId), CancellationToken.None);
                }
            }
        }
    }

    public async Task<TeacherProfileResponse?> ReviewProfileAsync(
        string accountId,
        string reviewerId,
        ReviewDecisionRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Decision is not ("Approved" or "Rejected") ||
            request.Note?.Length > 500)
        {
            return null;
        }
        var profile = await _profiles.Find(item => item.AccountId == accountId && item.Status == "Pending")
            .FirstOrDefaultAsync(cancellationToken);
        if (profile is null)
        {
            return null;
        }
        var account = await _accounts.Find(item => item.Id == accountId).FirstOrDefaultAsync(cancellationToken);
        if (account is { IsDeactivated: true })
        {
            return null;
        }
        profile.Status = request.Decision;
        profile.ReviewNote = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
        profile.ReviewedByAccountId = reviewerId;
        profile.ReviewedAtUtc = DateTime.UtcNow;
        await _profiles.ReplaceOneAsync(item => item.AccountId == accountId, profile, cancellationToken: cancellationToken);

        await _accounts.UpdateOneAsync(
            item => item.Id == accountId,
            Builders<AuthAccount>.Update.Set(item => item.IsActive, request.Decision == "Approved"),
            cancellationToken: cancellationToken);

        return ToResponse(profile);
    }

    public async Task<HrmsFile?> GetProfileFileAsync(
        string fileId,
        string requesterId,
        bool isAdministrator,
        CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(fileId, out var objectId))
        {
            return null;
        }
        var profile = await _profiles.Find(item =>
                item.PhotoFileId == fileId || item.IdProofFileId == fileId)
            .FirstOrDefaultAsync(cancellationToken);
        if (profile is null || (!isAdministrator && profile.AccountId != requesterId))
        {
            return null;
        }
        try
        {
            var file = await _documents.OpenDownloadStreamAsync(objectId, cancellationToken: cancellationToken);
            var contentType = ReadStringMetadata(file.FileInfo.Metadata, "contentType");
            return new HrmsFile(file, contentType);
        }
        catch (GridFSFileNotFoundException)
        {
            return null;
        }
    }

    public async Task<HrmsResult<AttendanceResponse>> CheckInAsync(
        string accountId,
        string teacherName,
        double latitude,
        double longitude,
        IFormFile photo,
        CancellationToken cancellationToken,
        string? branchCode = null)
    {
        if (!IsValidCoordinates(latitude, longitude) || !IsAllowedFile(photo, true))
        {
            return new HrmsResult<AttendanceResponse>(null, StatusCodes.Status400BadRequest,
                "Provide valid location coordinates and a JPEG/PNG selfie no larger than 10 MB.");
        }
        var profile = await _profiles.Find(item => item.AccountId == accountId && item.Status == "Approved")
            .FirstOrDefaultAsync(cancellationToken);
        if (profile is null)
        {
            return new HrmsResult<AttendanceResponse>(null, StatusCodes.Status403Forbidden,
                "Principal approval is required before attendance can be marked.");
        }
        var (fenceId, normalizedBranch) = NormalizeFenceKey(branchCode);
        var fence = await _geofences.Find(item => item.Id == fenceId && item.Enabled)
            .FirstOrDefaultAsync(cancellationToken);
        if (fence is null)
        {
            var missingMessage = normalizedBranch == "school"
                ? "The principal has not saved an active school geofence."
                : $"The principal has not saved an active geofence for branch '{normalizedBranch}'.";
            return new HrmsResult<AttendanceResponse>(null, StatusCodes.Status409Conflict, missingMessage);
        }
        var distance = DistanceMeters(latitude, longitude, fence.Latitude, fence.Longitude);
        if (distance > fence.RadiusMeters)
        {
            return new HrmsResult<AttendanceResponse>(null, StatusCodes.Status403Forbidden,
                $"Attendance is allowed only inside the school boundary ({Math.Round(distance)} m away; radius {fence.RadiusMeters} m).");
        }
        var localNow = DateTimeOffset.UtcNow.ToOffset(IndiaOffset);
        var date = localNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        if (await _attendance.Find(item => item.AccountId == accountId && item.Date == date).AnyAsync(cancellationToken))
        {
            return new HrmsResult<AttendanceResponse>(null, StatusCodes.Status409Conflict,
                "You have already checked in today.");
        }
        var policy = await _policies.Find(item => item.Id == "school").FirstOrDefaultAsync(cancellationToken);
        var lateMinutes = GetLateMinutes(localNow, policy?.SchoolStartTime ?? "08:00", policy?.GraceMinutes ?? 10);
        var photoId = await StoreFileAsync(photo, "attendance-selfie", cancellationToken, _attendancePhotos);
        var attendance = new TeacherAttendance
        {
            AccountId = accountId,
            TeacherName = teacherName,
            Date = date,
            CheckInAtUtc = localNow.UtcDateTime,
            LateMinutes = lateMinutes,
            CheckInDistanceMeters = (int)Math.Round(distance),
            CheckInPhotoFileId = photoId,
            BranchCode = normalizedBranch
        };
        try
        {
            await _attendance.InsertOneAsync(attendance, cancellationToken: cancellationToken);
        }
        catch (MongoWriteException exception) when (exception.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            await _attendancePhotos.DeleteAsync(new ObjectId(photoId), cancellationToken);
            return new HrmsResult<AttendanceResponse>(null, StatusCodes.Status409Conflict,
                "You have already checked in today.");
        }
        return new HrmsResult<AttendanceResponse>(ToResponse(attendance), StatusCodes.Status201Created);
    }

    public async Task<HrmsResult<AttendanceResponse>> CheckOutAsync(
        string accountId,
        double latitude,
        double longitude,
        CancellationToken cancellationToken,
        string? branchCode = null)
    {
        if (!IsValidCoordinates(latitude, longitude))
        {
            return new HrmsResult<AttendanceResponse>(null, StatusCodes.Status400BadRequest, "Provide valid location coordinates.");
        }
        if (await _profiles.Find(item => item.AccountId == accountId && item.Status == "Approved")
                .FirstOrDefaultAsync(cancellationToken) is null)
        {
            return new HrmsResult<AttendanceResponse>(null, StatusCodes.Status403Forbidden,
                "Principal approval is required before attendance can be marked.");
        }
        var (fenceId, normalizedBranch) = NormalizeFenceKey(branchCode);
        var fence = await _geofences.Find(item => item.Id == fenceId && item.Enabled)
            .FirstOrDefaultAsync(cancellationToken);
        if (fence is null)
        {
            var missingMessage = normalizedBranch == "school"
                ? "The school geofence is not active."
                : $"The geofence for branch '{normalizedBranch}' is not active.";
            return new HrmsResult<AttendanceResponse>(null, StatusCodes.Status409Conflict, missingMessage);
        }
        var distance = DistanceMeters(latitude, longitude, fence.Latitude, fence.Longitude);
        if (distance > fence.RadiusMeters)
        {
            return new HrmsResult<AttendanceResponse>(null, StatusCodes.Status403Forbidden,
                $"Check-out is allowed only inside the school boundary ({Math.Round(distance)} m away).");
        }
        var localNow = DateTimeOffset.UtcNow.ToOffset(IndiaOffset);
        var date = localNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var record = await _attendance.Find(item =>
                item.AccountId == accountId && item.Date == date && item.CheckOutAtUtc == null)
            .FirstOrDefaultAsync(cancellationToken);
        if (record is null)
        {
            var checkedIn = await _attendance.Find(item => item.AccountId == accountId && item.Date == date)
                .AnyAsync(cancellationToken);
            return new HrmsResult<AttendanceResponse>(null,
                checkedIn ? StatusCodes.Status409Conflict : StatusCodes.Status404NotFound,
                checkedIn ? "You have already checked out today." : "Check in before checking out.");
        }
        record.CheckOutAtUtc = localNow.UtcDateTime;
        record.CheckOutDistanceMeters = (int)Math.Round(distance);
        await _attendance.ReplaceOneAsync(item => item.Id == record.Id, record, cancellationToken: cancellationToken);
        return new HrmsResult<AttendanceResponse>(ToResponse(record), StatusCodes.Status200OK);
    }

    public async Task<IReadOnlyList<AttendanceResponse>> GetAttendanceAsync(
        string? accountId,
        string? fromDate,
        string? toDate,
        CancellationToken cancellationToken)
    {
        var filter = Builders<TeacherAttendance>.Filter.Empty;
        if (!string.IsNullOrWhiteSpace(accountId))
        {
            filter &= Builders<TeacherAttendance>.Filter.Eq(item => item.AccountId, accountId);
        }
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            filter &= Builders<TeacherAttendance>.Filter.Gte(item => item.Date, fromDate);
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            filter &= Builders<TeacherAttendance>.Filter.Lte(item => item.Date, toDate);
        }
        var records = await _attendance.Find(filter)
            .SortByDescending(item => item.Date)
            .Limit(1000)
            .ToListAsync(cancellationToken);
        return records.Select(ToResponse).ToArray();
    }

    public async Task<PagedAttendanceResponse> GetAttendanceHistoryAsync(
        string? accountId,
        string? fromDate,
        string? toDate,
        int page,
        int pageSize,
        string? branchCode,
        CancellationToken cancellationToken)
    {
        var safePage = Math.Max(1, page);
        var safePageSize = Math.Clamp(pageSize, 1, 50);
        var filter = Builders<TeacherAttendance>.Filter.Empty;
        if (!string.IsNullOrWhiteSpace(accountId))
        {
            filter &= Builders<TeacherAttendance>.Filter.Eq(item => item.AccountId, accountId.Trim());
        }
        if (!string.IsNullOrWhiteSpace(fromDate))
        {
            filter &= Builders<TeacherAttendance>.Filter.Gte(item => item.Date, fromDate.Trim());
        }
        if (!string.IsNullOrWhiteSpace(toDate))
        {
            filter &= Builders<TeacherAttendance>.Filter.Lte(item => item.Date, toDate.Trim());
        }
        var normalizedBranch = branchCode?.Trim();
        if (!string.IsNullOrWhiteSpace(normalizedBranch) &&
            !normalizedBranch.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            filter &= Builders<TeacherAttendance>.Filter.Eq(
                item => item.BranchCode,
                normalizedBranch.ToUpperInvariant());
        }

        var totalCount = (int)await _attendance.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)safePageSize));
        var currentPage = Math.Min(safePage, totalPages);
        var items = await _attendance.Find(filter)
            .SortByDescending(item => item.Date)
            .ThenByDescending(item => item.CheckInAtUtc)
            .Skip((currentPage - 1) * safePageSize)
            .Limit(safePageSize)
            .ToListAsync(cancellationToken);

        return new PagedAttendanceResponse(
            items.Select(ToResponse).ToArray(),
            totalCount,
            currentPage,
            safePageSize,
            totalPages);
    }

    public async Task<HrmsDashboardResponse> GetDashboardAsync(
        string? branchCode,
        CancellationToken cancellationToken)
    {
        var normalizedBranch = string.IsNullOrWhiteSpace(branchCode) ||
                               branchCode.Trim().Equals("ALL", StringComparison.OrdinalIgnoreCase)
            ? null
            : branchCode.Trim().ToUpperInvariant();

        var localToday = DateTimeOffset.UtcNow.ToOffset(IndiaOffset).Date;
        var todayDate = localToday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var weekStartDate = localToday.AddDays(-6).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var staffRoles = new[] { "Teacher", "Principal", "OfficeStaff", "Librarian", "Accountant" };
        var staffAccounts = await _accounts
            .Find(item => item.IsActive && staffRoles.Contains(item.Role))
            .SortBy(item => item.DisplayName)
            .Limit(500)
            .ToListAsync(cancellationToken);

        if (normalizedBranch is not null)
        {
            staffAccounts = staffAccounts
                .Where(account => string.IsNullOrWhiteSpace(account.BranchCode) ||
                                  string.Equals(account.BranchCode, normalizedBranch, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var erpRecords = database.GetCollection<ErpRecord>("erpRecords");
        var empFilter = Builders<ErpRecord>.Filter.Eq(r => r.ModuleId, "employees");
        if (normalizedBranch is not null)
        {
            empFilter &= Builders<ErpRecord>.Filter.Or(
                Builders<ErpRecord>.Filter.Eq(r => r.BranchCode, normalizedBranch),
                Builders<ErpRecord>.Filter.Eq(r => r.BranchCode, null),
                Builders<ErpRecord>.Filter.Eq(r => r.BranchCode, string.Empty));
        }
        var directoryStaff = await erpRecords.Find(empFilter).Limit(500).ToListAsync(cancellationToken);

        var allEmployees = staffAccounts
            .Select(account => new HrmsEmployeeOption(
                account.Id!,
                account.DisplayName,
                account.Username,
                account.Role,
                account.BranchCode))
            .ToList();

        var seenNames = allEmployees
            .Select(item => item.DisplayName.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var staff in directoryStaff)
        {
            var name = staff.Fields.TryGetValue("fullName", out var fullName) && !string.IsNullOrWhiteSpace(fullName)
                ? fullName.Trim()
                : staff.Title.Trim();
            if (string.IsNullOrWhiteSpace(name) || !seenNames.Add(name))
            {
                continue;
            }
            var designation = staff.Fields.TryGetValue("designation", out var des) && !string.IsNullOrWhiteSpace(des)
                ? des
                : "Staff";
            allEmployees.Add(new HrmsEmployeeOption(
                $"emp:{staff.Id}",
                name,
                string.Empty,
                designation,
                string.IsNullOrWhiteSpace(staff.BranchCode) ? null : staff.BranchCode));
        }

        var attendanceFilter = Builders<TeacherAttendance>.Filter.And(
            Builders<TeacherAttendance>.Filter.Gte(item => item.Date, weekStartDate),
            Builders<TeacherAttendance>.Filter.Lte(item => item.Date, todayDate));
        if (normalizedBranch is not null)
        {
            attendanceFilter &= Builders<TeacherAttendance>.Filter.Or(
                Builders<TeacherAttendance>.Filter.Eq(item => item.BranchCode, normalizedBranch),
                Builders<TeacherAttendance>.Filter.Eq(item => item.BranchCode, null),
                Builders<TeacherAttendance>.Filter.Eq(item => item.BranchCode, string.Empty));
        }

        var weekPunches = await _attendance.Find(attendanceFilter)
            .SortByDescending(item => item.CheckInAtUtc)
            .Limit(3500)
            .ToListAsync(cancellationToken);

        var todayPunches = weekPunches
            .Where(item => item.Date == todayDate)
            .Select(ToResponse)
            .ToArray();

        var punchedAccountIds = todayPunches
            .Select(item => item.AccountId)
            .ToHashSet(StringComparer.Ordinal);
        var punchedNames = todayPunches
            .Select(item => item.TeacherName.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var absentEmployees = allEmployees
            .Where(emp => !punchedAccountIds.Contains(emp.AccountId) && !punchedNames.Contains(emp.DisplayName.Trim()))
            .Select(emp => new HrmsAbsentEmployee(emp.AccountId, emp.DisplayName, emp.Role, emp.BranchCode))
            .ToArray();

        var lateEmployees = todayPunches
            .Where(item => item.LateMinutes > 0)
            .OrderByDescending(item => item.LateMinutes)
            .ToArray();

        var totalEmployees = Math.Max(allEmployees.Count, todayPunches.Length);
        var weeklyTrend = Enumerable.Range(0, 7)
            .Select(offset =>
            {
                var day = localToday.AddDays(-6 + offset);
                var dateStr = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                var dayLabel = day.ToString("ddd", CultureInfo.InvariantCulture);
                var dayRecords = weekPunches.Where(p => p.Date == dateStr).ToList();
                var lateCount = dayRecords.Count(p => p.LateMinutes > 0);
                var presentCount = dayRecords.Count;
                var absentCount = Math.Max(0, totalEmployees - presentCount);
                return new HrmsDailyTrendPoint(dateStr, dayLabel, presentCount, lateCount, absentCount);
            })
            .ToArray();

        var pendingApprovalsCount = await CountActivePendingApprovalsAsync(database, cancellationToken);

        return new HrmsDashboardResponse(
            todayDate,
            totalEmployees,
            todayPunches.Length,
            todayPunches.Length,
            absentEmployees.Length,
            lateEmployees.Length,
            pendingApprovalsCount,
            todayPunches,
            absentEmployees,
            lateEmployees,
            weeklyTrend,
            allEmployees);
    }

    public async Task<HrmsResult<LeaveResponse>> CreateLeaveAsync(
        string accountId,
        string teacherName,
        CreateLeaveRequest request,
        CancellationToken cancellationToken)
    {
        var allowedTypes = new[] { "Casual leave", "Sick leave", "Annual leave", "Unpaid leave" };
        if (!allowedTypes.Contains(request.LeaveType, StringComparer.Ordinal) ||
            request.ToDate < request.FromDate ||
            string.IsNullOrWhiteSpace(request.Reason) ||
            request.Reason.Trim().Length > 1000)
        {
            return new HrmsResult<LeaveResponse>(null, StatusCodes.Status400BadRequest, "Enter valid leave dates, type, and reason.");
        }
        var leave = new TeacherLeave
        {
            AccountId = accountId,
            TeacherName = teacherName,
            LeaveType = request.LeaveType,
            FromDateUtc = request.FromDate.UtcDateTime,
            ToDateUtc = request.ToDate.UtcDateTime,
            Reason = request.Reason.Trim(),
            Status = "Pending",
            CreatedAtUtc = DateTime.UtcNow
        };
        await _leaves.InsertOneAsync(leave, cancellationToken: cancellationToken);
        await AddNotificationAsync("LeaveRequested", $"Leave request from {teacherName}", leave.Id, cancellationToken);
        return new HrmsResult<LeaveResponse>(ToResponse(leave), StatusCodes.Status201Created);
    }

    public async Task<IReadOnlyList<LeaveResponse>> GetLeavesAsync(string? accountId, CancellationToken cancellationToken)
    {
        var records = await _leaves.Find(item => accountId == null || item.AccountId == accountId)
            .SortByDescending(item => item.CreatedAtUtc)
            .Limit(500)
            .ToListAsync(cancellationToken);
        return records.Select(ToResponse).ToArray();
    }

    public async Task<LeaveResponse?> ReviewLeaveAsync(
        string leaveId,
        ReviewDecisionRequest request,
        CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(leaveId, out _) ||
            request.Decision is not ("Approved" or "Rejected") ||
            request.Note?.Length > 500)
        {
            return null;
        }
        var leave = await _leaves.Find(item => item.Id == leaveId && item.Status == "Pending")
            .FirstOrDefaultAsync(cancellationToken);
        if (leave is null)
        {
            return null;
        }
        leave.Status = request.Decision;
        leave.ReviewNote = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
        await _leaves.ReplaceOneAsync(item => item.Id == leaveId, leave, cancellationToken: cancellationToken);
        return ToResponse(leave);
    }

    public async Task<HrmsResult<DoubtResponse>> CreateDoubtAsync(
        string accountId,
        string studentName,
        string grade,
        string section,
        CreateDoubtRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Question) || request.Question.Trim().Length > 2000)
        {
            return new HrmsResult<DoubtResponse>(null, StatusCodes.Status400BadRequest, "Enter a question up to 2,000 characters.");
        }
        var doubt = new StudentDoubt
        {
            StudentAccountId = accountId,
            StudentName = studentName,
            Grade = grade,
            Section = section,
            Question = request.Question.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
        await _doubts.InsertOneAsync(doubt, cancellationToken: cancellationToken);
        await AddNotificationAsync("StudentDoubt", $"New student question from {studentName}", doubt.Id, cancellationToken);
        return new HrmsResult<DoubtResponse>(ToResponse(doubt), StatusCodes.Status201Created);
    }

    public async Task<IReadOnlyList<DoubtResponse>> GetDoubtsAsync(
        string? studentAccountId,
        string? grade,
        string? section,
        CancellationToken cancellationToken)
    {
        var filter = Builders<StudentDoubt>.Filter.Empty;
        if (studentAccountId is not null)
        {
            filter &= Builders<StudentDoubt>.Filter.Eq(item => item.StudentAccountId, studentAccountId);
        }
        if (grade is not null)
        {
            filter &= Builders<StudentDoubt>.Filter.Eq(item => item.Grade, grade);
        }
        if (section is not null)
        {
            filter &= Builders<StudentDoubt>.Filter.Eq(item => item.Section, section);
        }
        var records = await _doubts.Find(filter)
            .SortByDescending(item => item.CreatedAtUtc)
            .Limit(500)
            .ToListAsync(cancellationToken);
        return records.Select(ToResponse).ToArray();
    }

    public async Task<DoubtResponse?> ReplyToDoubtAsync(
        string doubtId,
        string teacherAccountId,
        string? grade,
        string? section,
        ReplyDoubtRequest request,
        CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(doubtId, out _) ||
            string.IsNullOrWhiteSpace(request.Answer) ||
            request.Answer.Trim().Length > 2000)
        {
            return null;
        }
        var doubt = await _doubts.Find(item => item.Id == doubtId).FirstOrDefaultAsync(cancellationToken);
        if (doubt is null)
        {
            return null;
        }
        if (grade is not null &&
            (!string.Equals(doubt.Grade, grade, StringComparison.OrdinalIgnoreCase) ||
             !string.Equals(doubt.Section, section, StringComparison.OrdinalIgnoreCase)))
        {
            return null;
        }
        doubt.Answer = request.Answer.Trim();
        doubt.AnsweredByAccountId = teacherAccountId;
        doubt.AnsweredAtUtc = DateTime.UtcNow;
        await _doubts.ReplaceOneAsync(item => item.Id == doubtId, doubt, cancellationToken: cancellationToken);
        return ToResponse(doubt);
    }

    public async Task<PayrollSummaryResponse?> GetPayrollSummaryAsync(
        string month,
        string accountId,
        decimal monthlySalary,
        CancellationToken cancellationToken)
    {
        if (!DateTime.TryParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out _) ||
            monthlySalary < 0 ||
            string.IsNullOrWhiteSpace(accountId))
        {
            return null;
        }
        var teacher = await _accounts.Find(item => item.Id == accountId && item.Role == "Teacher")
            .FirstOrDefaultAsync(cancellationToken);
        if (teacher is null)
        {
            return null;
        }
        var monthStart = DateTime.ParseExact(month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var startDate = monthStart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var endDate = monthStart.AddMonths(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var monthFilter = Builders<TeacherAttendance>.Filter.Eq(item => item.AccountId, accountId) &
            Builders<TeacherAttendance>.Filter.Gte(item => item.Date, startDate) &
            Builders<TeacherAttendance>.Filter.Lt(item => item.Date, endDate);
        var records = await _attendance.Find(monthFilter)
            .Limit(10000)
            .ToListAsync(cancellationToken);
        return new PayrollSummaryResponse(
            month,
            accountId,
            teacher.DisplayName,
            monthlySalary,
            records.Select(item => item.Date).Distinct(StringComparer.Ordinal).Count(),
            records.Count(item => item.LateMinutes > 0),
            records.Sum(item => item.LateMinutes),
            monthlySalary);
    }

    public async Task<IReadOnlyList<SchoolNotificationResponse>> GetNotificationsAsync(CancellationToken cancellationToken)
    {
        var deactivatedIds = (await _accounts.Find(a => a.IsDeactivated)
                .Project(a => a.Id)
                .ToListAsync(cancellationToken))
            .Where(id => !string.IsNullOrEmpty(id))
            .ToHashSet(StringComparer.Ordinal);

        var records = await _notifications.Find(item => !item.IsRead)
            .SortByDescending(item => item.CreatedAtUtc)
            .Limit(200)
            .ToListAsync(cancellationToken);

        return records
            .Where(item => string.IsNullOrEmpty(item.RelatedId) || !deactivatedIds.Contains(item.RelatedId))
            .Select(item => new SchoolNotificationResponse(
                item.Id!, item.Type, item.Message, item.RelatedId, new DateTimeOffset(item.CreatedAtUtc, TimeSpan.Zero), item.IsRead))
            .ToArray();
    }

    public async Task<bool> MarkNotificationReadAsync(string notificationId, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(notificationId, out _))
        {
            return false;
        }
        var result = await _notifications.UpdateOneAsync(
            item => item.Id == notificationId,
            Builders<SchoolNotification>.Update.Set(item => item.IsRead, true),
            cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    private async Task<string> StoreFileAsync(
        IFormFile file,
        string purpose,
        CancellationToken cancellationToken,
        GridFSBucket? bucket = null)
    {
        var stream = file.OpenReadStream();
        var header = new byte[8];
        var read = await stream.ReadAsync(header, cancellationToken);
        stream.Position = 0;
        var contentType = GetVerifiedContentType(header.AsSpan(0, read));
        if (contentType is null)
        {
            await stream.DisposeAsync();
            throw new InvalidDataException("The selected file type is not supported.");
        }
        var target = bucket ?? _documents;
        var metadata = new BsonDocument
        {
            { "contentType", contentType },
            { "purpose", purpose },
            { "originalName", Path.GetFileName(file.FileName) },
            { "uploadedAtUtc", DateTime.UtcNow }
        };
        await using (stream)
        {
            var id = await target.UploadFromStreamAsync(
                $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName).ToLowerInvariant()}",
                stream,
                new GridFSUploadOptions { Metadata = metadata },
                cancellationToken);
            return id.ToString();
        }
    }

    private async Task AddNotificationAsync(
        string type,
        string message,
        string? relatedId,
        CancellationToken cancellationToken) =>
        await _notifications.InsertOneAsync(
            new SchoolNotification
            {
                Type = type,
                Message = message,
                RelatedId = relatedId,
                CreatedAtUtc = DateTime.UtcNow
            },
            cancellationToken: cancellationToken);

    private static bool IsAllowedFile(IFormFile? file, bool imageOnly)
    {
        if (file is null || file.Length is <= 0 or > MaximumDocumentBytes)
        {
            return false;
        }
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return imageOnly
            ? extension is ".jpg" or ".jpeg" or ".png"
            : extension is ".jpg" or ".jpeg" or ".png" or ".pdf";
    }

    private static string? GetVerifiedContentType(ReadOnlySpan<byte> header)
    {
        if (header.Length >= 3 && header[0] == 0xff && header[1] == 0xd8 && header[2] == 0xff)
        {
            return "image/jpeg";
        }
        if (header.Length >= 8 && header[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
        {
            return "image/png";
        }
        if (header.Length >= 5 && Encoding.ASCII.GetString(header[..5]) == "%PDF-")
        {
            return "application/pdf";
        }
        return null;
    }

    private static int GetLateMinutes(DateTimeOffset punch, string startTime, int graceMinutes)
    {
        if (!TimeOnly.TryParseExact(startTime, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
        {
            start = new TimeOnly(8, 0);
        }
        var localDate = punch.Date;
        var shiftStart = new DateTimeOffset(
            localDate.Add(start.ToTimeSpan()),
            IndiaOffset).AddMinutes(graceMinutes);
        return Math.Max(0, (int)Math.Floor((punch - shiftStart).TotalMinutes));
    }

    private static bool IsValidCoordinates(double latitude, double longitude) =>
        double.IsFinite(latitude) && double.IsFinite(longitude) &&
        latitude is >= -90 and <= 90 && longitude is >= -180 and <= 180;

    private static double DistanceMeters(double latitude1, double longitude1, double latitude2, double longitude2)
    {
        const double earthRadius = 6_371_000;
        var lat1 = DegreesToRadians(latitude1);
        var lat2 = DegreesToRadians(latitude2);
        var latitudeDelta = DegreesToRadians(latitude2 - latitude1);
        var longitudeDelta = DegreesToRadians(longitude2 - longitude1);
        var a = Math.Pow(Math.Sin(latitudeDelta / 2), 2) +
            Math.Cos(lat1) * Math.Cos(lat2) * Math.Pow(Math.Sin(longitudeDelta / 2), 2);
        return earthRadius * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    private static double DegreesToRadians(double value) => value * Math.PI / 180;

    private static GeofenceResponse ToResponse(SchoolGeofence geofence) =>
        new(geofence.Latitude, geofence.Longitude, geofence.RadiusMeters, geofence.Enabled,
            new DateTimeOffset(geofence.UpdatedAtUtc, TimeSpan.Zero),
            string.IsNullOrWhiteSpace(geofence.BranchCode) ? "school" : geofence.BranchCode);

    private static TeacherProfileResponse ToResponse(TeacherProfile profile) =>
        ToResponse(profile, (AuthAccount?)null);

    private static TeacherProfileResponse ToResponse(TeacherProfile profile, AuthAccount? acc) =>
        new(
            profile.AccountId,
            profile.Name,
            profile.FatherName,
            profile.MotherName,
            profile.Gender,
            profile.Email,
            profile.Address,
            profile.IdProofType,
            profile.IdProofNumber,
            profile.Status,
            profile.PhotoFileId,
            profile.IdProofFileId,
            new DateTimeOffset(profile.SubmittedAtUtc, TimeSpan.Zero),
            profile.ReviewNote,
            profile.BranchCode,
            acc?.Username ?? profile.Username,
            acc?.Role ?? profile.Role,
            acc?.Grade,
            acc?.Section,
            acc?.IsDeactivated ?? false);

    private static TeacherProfileResponse ToResponse(TeacherProfile profile, AccountResponse acc) =>
        new(
            profile.AccountId,
            profile.Name,
            profile.FatherName,
            profile.MotherName,
            profile.Gender,
            profile.Email,
            profile.Address,
            profile.IdProofType,
            profile.IdProofNumber,
            profile.Status,
            profile.PhotoFileId,
            profile.IdProofFileId,
            new DateTimeOffset(profile.SubmittedAtUtc, TimeSpan.Zero),
            profile.ReviewNote,
            profile.BranchCode,
            acc.Username,
            acc.Role,
            acc.Grade,
            acc.Section,
            acc.IsDeactivated);

    private static AttendanceResponse ToResponse(TeacherAttendance record) =>
        new(record.Id!, record.AccountId, record.TeacherName, record.Date,
            new DateTimeOffset(record.CheckInAtUtc, TimeSpan.Zero),
            record.CheckOutAtUtc is null ? null : new DateTimeOffset(record.CheckOutAtUtc.Value, TimeSpan.Zero),
            record.LateMinutes, record.CheckInDistanceMeters, record.CheckOutDistanceMeters, record.CheckInPhotoFileId,
            record.BranchCode);

    private static LeaveResponse ToResponse(TeacherLeave record) =>
        new(record.Id!, record.AccountId, record.TeacherName, record.LeaveType,
            new DateTimeOffset(record.FromDateUtc, TimeSpan.Zero),
            new DateTimeOffset(record.ToDateUtc, TimeSpan.Zero),
            record.Reason, record.Status, new DateTimeOffset(record.CreatedAtUtc, TimeSpan.Zero));

    private static DoubtResponse ToResponse(StudentDoubt record) =>
        new(record.Id!, record.StudentAccountId, record.StudentName, record.Grade, record.Section,
            record.Question, record.Answer, new DateTimeOffset(record.CreatedAtUtc, TimeSpan.Zero));

    private static string ReadStringMetadata(BsonDocument? metadata, string key) =>
        metadata is not null && metadata.TryGetValue(key, out var value) && value.IsString
            ? value.AsString
            : "application/octet-stream";
}

public sealed record HrmsFile(GridFSDownloadStream Stream, string ContentType);
