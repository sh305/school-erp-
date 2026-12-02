using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Security.Claims;
using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ErpScreenAttribute(string moduleId) : Attribute
{
    public string ModuleId { get; } = moduleId;
}

public sealed record ErpScreenServiceDescriptor(string ModuleId, Type ServiceType);

public static class ErpScreenCatalog
{
    public static IReadOnlyList<ErpScreenServiceDescriptor> GetScreens()
    {
        var screens = typeof(ErpScreenCatalog).Assembly
            .GetTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                typeof(IErpScreenService).IsAssignableFrom(type))
            .Select(type => new
            {
                ServiceType = type,
                Attribute = type.GetCustomAttribute<ErpScreenAttribute>()
            })
            .Where(item => item.Attribute is not null)
            .Select(item => new ErpScreenServiceDescriptor(
                item.Attribute!.ModuleId,
                item.ServiceType))
            .OrderBy(item => item.ModuleId, StringComparer.Ordinal)
            .ToArray();

        var duplicate = screens
            .GroupBy(screen => screen.ModuleId, StringComparer.Ordinal)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
        {
            throw new InvalidOperationException($"More than one ERP screen service is registered for '{duplicate.Key}'.");
        }

        return screens;
    }

    public static IServiceCollection AddErpScreenServices(this IServiceCollection services)
    {
        foreach (var screen in GetScreens())
        {
            var serviceContract = screen.ServiceType.GetInterfaces()
                .SingleOrDefault(contract =>
                    contract != typeof(IErpScreenService) &&
                    typeof(IErpScreenService).IsAssignableFrom(contract));
            if (serviceContract is null)
            {
                throw new InvalidOperationException(
                    $"ERP screen service '{screen.ServiceType.Name}' must implement its own service interface.");
            }

            services.AddScoped(screen.ServiceType);
            services.AddScoped(serviceContract, provider =>
                provider.GetRequiredService(screen.ServiceType));
            services.AddScoped<IErpScreenService>(provider =>
                (IErpScreenService)provider.GetRequiredService(screen.ServiceType));
        }

        return services;
    }
}

public sealed class ErpRecord
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public required string ModuleId { get; set; }
    public string? BranchCode { get; set; }
    public required string Title { get; set; }
    public required string Status { get; set; }
    public required Dictionary<string, string> Fields { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}

public sealed record SaveErpRecordRequest(
    string Title,
    string? Status,
    Dictionary<string, string?> Fields);

public enum ErpScreenMutationStatus
{
    Succeeded,
    Invalid,
    NotFound,
    Forbidden
}

public sealed record ErpScreenMutationResult(
    ErpScreenMutationStatus Status,
    ErpRecord? Record = null,
    string? Error = null);

public interface IErpScreenService
{
    string ModuleId { get; }
    Task<IReadOnlyList<ErpRecord>> GetRecordsAsync(CancellationToken cancellationToken, string? branchCode = null);
    Task<ErpRecord?> GetRecordAsync(string id, CancellationToken cancellationToken);
    Task<ErpScreenMutationResult> CreateAsync(
        SaveErpRecordRequest request,
        ClaimsPrincipal user,
        CancellationToken cancellationToken,
        string? branchCode = null);
    Task<ErpScreenMutationResult> UpdateAsync(
        string id,
        SaveErpRecordRequest request,
        ClaimsPrincipal user,
        CancellationToken cancellationToken,
        string? branchCode = null);
    Task<ErpScreenMutationResult> DeleteAsync(
        string id,
        ClaimsPrincipal user,
        CancellationToken cancellationToken);
}

public abstract class ErpScreenModel
{
    public static bool TryNormalize(
        Type modelType,
        IReadOnlyDictionary<string, string?>? fields,
        out Dictionary<string, string> normalizedFields,
        out string error)
    {
        normalizedFields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (fields is null || fields.Count > 30)
        {
            error = "Provide no more than 30 fields.";
            return false;
        }

        if (fields.Any(field =>
                string.IsNullOrWhiteSpace(field.Key) ||
                field.Key.Length > 80 ||
                (field.Value?.Length ?? 0) > 2000))
        {
            error = "Each field name must be at most 80 characters and each value at most 2,000 characters.";
            return false;
        }

        var properties = modelType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Select(property => new
            {
                Property = property,
                JsonName = property.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name
            })
            .Where(item => item.JsonName is not null)
            .ToArray();
        var propertyNames = properties.Select(item => item.JsonName!)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var unknownFields = fields.Keys.Where(key => !propertyNames.Contains(key)).ToArray();
        if (unknownFields.Length > 0)
        {
            error = $"Unknown field(s): {string.Join(", ", unknownFields)}.";
            return false;
        }

        if (Activator.CreateInstance(modelType) is not ErpScreenModel model)
        {
            throw new InvalidOperationException($"ERP screen model '{modelType.Name}' must have a public parameterless constructor.");
        }

        foreach (var item in properties)
        {
            fields.TryGetValue(item.JsonName!, out var rawValue);
            var value = rawValue?.Trim();
            var targetType = Nullable.GetUnderlyingType(item.Property.PropertyType) ?? item.Property.PropertyType;

            if (string.IsNullOrEmpty(value))
            {
                item.Property.SetValue(model, null);
                continue;
            }

            object? parsedValue;
            if (targetType == typeof(string))
            {
                parsedValue = value;
            }
            else if (targetType == typeof(decimal) &&
                     decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
            {
                parsedValue = number;
            }
            else if (targetType == typeof(DateTimeOffset) &&
                     DateTimeOffset.TryParse(
                         value,
                         CultureInfo.InvariantCulture,
                         DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                         out var date))
            {
                parsedValue = date;
            }
            else if (targetType == typeof(bool) && bool.TryParse(value, out var boolean))
            {
                parsedValue = boolean;
            }
            else
            {
                error = $"'{item.JsonName}' has an invalid value.";
                return false;
            }

            item.Property.SetValue(model, parsedValue);
        }

        var validationResults = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            validationResults,
            validateAllProperties: true);
        if (!isValid)
        {
            error = string.Join(" ", validationResults
                .Select(result => result.ErrorMessage)
                .Where(message => !string.IsNullOrWhiteSpace(message)));
            return false;
        }

        foreach (var item in properties)
        {
            var value = item.Property.GetValue(model);
            normalizedFields[item.JsonName!] = value switch
            {
                null => string.Empty,
                DateTimeOffset date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                bool boolean => boolean ? "true" : "false",
                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                _ => value.ToString() ?? string.Empty
            };
        }

        error = string.Empty;
        return true;
    }
}

public abstract class ErpScreenService<TModel>(
    IMongoDatabase database,
    string moduleId) : IErpScreenService
    where TModel : ErpScreenModel
{
    private readonly IMongoCollection<ErpRecord> _records =
        database.GetCollection<ErpRecord>("erpRecords");

    public string ModuleId { get; } = moduleId;

    private static readonly HashSet<string> GlobalModules = new(StringComparer.OrdinalIgnoreCase)
    {
        "setup-organization-profile",
        "setup-branch-master",
        "setup-academic-session",
        "setup-system-preferences",
        "setup-subjects-streams",
        "roles-permissions",
        "role-menu-permissions",
        "user-accounts",
        "user-branch-access",
        "security-audit-logs"
    };

    public async Task<IReadOnlyList<ErpRecord>> GetRecordsAsync(
        CancellationToken cancellationToken,
        string? branchCode = null)
    {
        var filter = Builders<ErpRecord>.Filter.Eq(record => record.ModuleId, ModuleId);
        var normalizedBranch = NormalizeBranchCode(branchCode);
        if (!string.IsNullOrEmpty(normalizedBranch) && !GlobalModules.Contains(ModuleId))
        {
            filter = Builders<ErpRecord>.Filter.And(
                filter,
                Builders<ErpRecord>.Filter.Or(
                    Builders<ErpRecord>.Filter.Eq(record => record.BranchCode, normalizedBranch),
                    Builders<ErpRecord>.Filter.Eq(record => record.BranchCode, null),
                    Builders<ErpRecord>.Filter.Eq(record => record.BranchCode, string.Empty)));
        }

        return await _records.Find(filter)
            .SortByDescending(record => record.UpdatedAtUtc)
            .Limit(200)
            .ToListAsync(cancellationToken);
    }

    public async Task<ErpRecord?> GetRecordAsync(string id, CancellationToken cancellationToken)
    {
        var filter = Builders<ErpRecord>.Filter.And(
            Builders<ErpRecord>.Filter.Eq(record => record.Id, id),
            Builders<ErpRecord>.Filter.Eq(record => record.ModuleId, ModuleId));
        return await _records.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ErpScreenMutationResult> CreateAsync(
        SaveErpRecordRequest request,
        ClaimsPrincipal user,
        CancellationToken cancellationToken,
        string? branchCode = null)
    {
        if (!TryCreateRecord(request, branchCode, out var record, out var error))
        {
            return new ErpScreenMutationResult(ErpScreenMutationStatus.Invalid, Error: error);
        }

        if (!ErpRecordAuthorization.CanManageRecordForClass(user, record!))
        {
            return new ErpScreenMutationResult(ErpScreenMutationStatus.Forbidden);
        }

        await _records.InsertOneAsync(record!, cancellationToken: cancellationToken);
        return new ErpScreenMutationResult(ErpScreenMutationStatus.Succeeded, record);
    }

    public async Task<ErpScreenMutationResult> UpdateAsync(
        string id,
        SaveErpRecordRequest request,
        ClaimsPrincipal user,
        CancellationToken cancellationToken,
        string? branchCode = null)
    {
        var filter = Builders<ErpRecord>.Filter.And(
            Builders<ErpRecord>.Filter.Eq(record => record.Id, id),
            Builders<ErpRecord>.Filter.Eq(record => record.ModuleId, ModuleId));
        var existing = await _records.Find(filter).FirstOrDefaultAsync(cancellationToken);
        if (existing is null)
        {
            return new ErpScreenMutationResult(ErpScreenMutationStatus.NotFound);
        }

        if (!ErpRecordAuthorization.CanManageRecordForClass(user, existing))
        {
            return new ErpScreenMutationResult(ErpScreenMutationStatus.Forbidden);
        }

        if (!TryCreateRecord(request, branchCode ?? existing.BranchCode, out var updatedRecord, out var error))
        {
            return new ErpScreenMutationResult(ErpScreenMutationStatus.Invalid, Error: error);
        }

        updatedRecord!.Id = existing.Id;
        updatedRecord.CreatedAtUtc = existing.CreatedAtUtc;
        updatedRecord.UpdatedAtUtc = DateTime.UtcNow;
        if (!ErpRecordAuthorization.CanManageRecordForClass(user, updatedRecord))
        {
            return new ErpScreenMutationResult(ErpScreenMutationStatus.Forbidden);
        }

        await _records.ReplaceOneAsync(filter, updatedRecord, cancellationToken: cancellationToken);
        return new ErpScreenMutationResult(ErpScreenMutationStatus.Succeeded, updatedRecord);
    }

    public async Task<ErpScreenMutationResult> DeleteAsync(
        string id,
        ClaimsPrincipal user,
        CancellationToken cancellationToken)
    {
        var filter = Builders<ErpRecord>.Filter.And(
            Builders<ErpRecord>.Filter.Eq(record => record.Id, id),
            Builders<ErpRecord>.Filter.Eq(record => record.ModuleId, ModuleId));
        var existing = await _records.Find(filter).FirstOrDefaultAsync(cancellationToken);
        if (existing is null)
        {
            return new ErpScreenMutationResult(ErpScreenMutationStatus.NotFound);
        }

        if (!ErpRecordAuthorization.CanManageRecordForClass(user, existing))
        {
            return new ErpScreenMutationResult(ErpScreenMutationStatus.Forbidden);
        }

        var result = await _records.DeleteOneAsync(filter, cancellationToken);
        return result.DeletedCount == 0
            ? new ErpScreenMutationResult(ErpScreenMutationStatus.NotFound)
            : new ErpScreenMutationResult(ErpScreenMutationStatus.Succeeded);
    }

    private static string NormalizeBranchCode(string? branchCode)
    {
        var trimmed = branchCode?.Trim() ?? string.Empty;
        return string.IsNullOrEmpty(trimmed) || trimmed.Equals("ALL", StringComparison.OrdinalIgnoreCase)
            ? string.Empty
            : trimmed;
    }

    private bool TryCreateRecord(
        SaveErpRecordRequest request,
        string? branchCode,
        out ErpRecord? record,
        out string error)
    {
        record = null;
        if (request is null ||
            string.IsNullOrWhiteSpace(request.Title) ||
            request.Title.Trim().Length > 150)
        {
            error = "Provide a title with no more than 150 characters.";
            return false;
        }

        if (!ErpScreenModel.TryNormalize(typeof(TModel), request.Fields, out var fields, out error))
        {
            return false;
        }

        var normalizedBranch = GlobalModules.Contains(ModuleId)
            ? string.Empty
            : NormalizeBranchCode(
                fields.TryGetValue("branch", out var fieldBranch) && !string.IsNullOrWhiteSpace(fieldBranch)
                    ? fieldBranch
                    : branchCode);

        var now = DateTime.UtcNow;
        record = new ErpRecord
        {
            ModuleId = ModuleId,
            BranchCode = normalizedBranch,
            Title = request.Title.Trim(),
            Status = string.IsNullOrWhiteSpace(request.Status)
                ? "Active"
                : request.Status.Trim()[..Math.Min(request.Status.Trim().Length, 40)],
            Fields = fields,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
        return true;
    }
}

public static class ErpRecordAuthorization
{
    public static bool IsSchoolAdministrator(ClaimsPrincipal user) =>
        user.IsInRole("SuperAdmin") || user.IsInRole("Principal");

    public static bool CanReadModule(ClaimsPrincipal user, string moduleId)
    {
        if (IsSchoolAdministrator(user))
        {
            return true;
        }

        return (user.IsInRole("Teacher") || user.IsInRole("Student")) &&
               moduleId.StartsWith("lms-", StringComparison.Ordinal);
    }

    public static bool CanManageLmsModule(ClaimsPrincipal user, string moduleId) =>
        IsSchoolAdministrator(user) ||
        (user.IsInRole("Teacher") &&
         moduleId.StartsWith("lms-", StringComparison.Ordinal) &&
         moduleId is "lms-notes" or "lms-homework" or "lms-papers" or "lms-quizzes");

    public static async Task<bool> HasMenuPermissionAsync(
        ClaimsPrincipal user,
        IMongoDatabase database,
        string screenId,
        string action,
        CancellationToken cancellationToken)
    {
        if (user.IsInRole("SuperAdmin"))
        {
            return true;
        }

        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrWhiteSpace(userId))
        {
            var records = await database.GetCollection<ErpRecord>("erpRecords")
                .Find(r => r.ModuleId == "role-menu-permissions")
                .Limit(2000)
                .ToListAsync(cancellationToken);

            var userRecords = records
                .Where(r => r.Fields.TryGetValue("userId", out var uid) &&
                            string.Equals(uid, userId, StringComparison.Ordinal))
                .ToList();

            if (userRecords.Count > 0)
            {
                return userRecords.Any(r =>
                {
                    var matchesMenu =
                        (r.Fields.TryGetValue("menuId", out var mid) &&
                         string.Equals(mid, screenId, StringComparison.OrdinalIgnoreCase)) ||
                        (r.Fields.TryGetValue("permissionKey", out var pkey) &&
                         pkey.EndsWith($":{screenId}", StringComparison.OrdinalIgnoreCase));
                    return matchesMenu &&
                           r.Fields.TryGetValue(action, out var flag) &&
                           string.Equals(flag, "true", StringComparison.OrdinalIgnoreCase);
                });
            }
        }

        return HasDefaultRolePermission(user, screenId, action);
    }

    private static bool HasDefaultRolePermission(ClaimsPrincipal user, string screenId, string action)
    {
        if (user.IsInRole("SuperAdmin") || user.IsInRole("Principal"))
        {
            return true;
        }

        if (user.IsInRole("Student"))
        {
            return action == "canView" && screenId.StartsWith("lms-", StringComparison.Ordinal);
        }

        if (user.IsInRole("Teacher"))
        {
            return action == "canView"
                ? screenId.StartsWith("lms-", StringComparison.Ordinal)
                : CanManageLmsModule(user, screenId);
        }

        if (user.IsInRole("Accountant"))
        {
            return screenId.StartsWith("fee-", StringComparison.Ordinal) ||
                   screenId.StartsWith("dues-", StringComparison.Ordinal) ||
                   screenId is "scholarships" or "expenses";
        }

        if (user.IsInRole("Librarian"))
        {
            return screenId.StartsWith("library-", StringComparison.Ordinal);
        }

        if (user.IsInRole("HRMS"))
        {
            return screenId is "employees" or "departments-designations" or "leave-requests" or "salary-structures" or "payroll-processing" ||
                   screenId.StartsWith("attendance", StringComparison.Ordinal);
        }

        if (user.IsInRole("LMS"))
        {
            return screenId.StartsWith("lms-", StringComparison.Ordinal) ||
                   screenId is "classes-sections" or "subjects" or "study-materials" or "homework-assignments" or "question-bank" or "examinations" or "exam-results";
        }

        if (user.IsInRole("Transport"))
        {
            return screenId.StartsWith("transport-", StringComparison.Ordinal);
        }

        return false;
    }

    public static bool CanManageRecordForClass(ClaimsPrincipal user, ErpRecord record)
    {
        if (IsSchoolAdministrator(user))
        {
            return true;
        }

        if (user.IsInRole("Student"))
        {
            return false;
        }

        if (user.IsInRole("Teacher") && record.ModuleId.StartsWith("lms-", StringComparison.Ordinal))
        {
            var grade = user.FindFirstValue("grade");
            var section = user.FindFirstValue("section");
            if (!string.IsNullOrWhiteSpace(grade) && !string.IsNullOrWhiteSpace(section))
            {
                return FieldMatches(record, "grade", grade) &&
                       FieldMatches(record, "section", section);
            }
        }

        return true;
    }

    public static bool FieldMatches(ErpRecord record, string name, string? expected) =>
        !string.IsNullOrWhiteSpace(expected) &&
        record.Fields.TryGetValue(name, out var value) &&
        string.Equals(value, expected, StringComparison.OrdinalIgnoreCase);

    public static async Task<(bool Allowed, string? EffectiveBranchCode)> ResolveBranchScopeAsync(
        ClaimsPrincipal user,
        IMongoDatabase database,
        string? requestedBranch,
        CancellationToken cancellationToken)
    {
        if (IsSchoolAdministrator(user))
        {
            return (true, requestedBranch);
        }

        var username = user.Identity?.Name ?? string.Empty;
        var displayName = user.FindFirstValue("displayName") ?? string.Empty;
        var mappingRecords = await database.GetCollection<ErpRecord>("erpRecords")
            .Find(r => r.ModuleId == "user-branch-access")
            .Limit(500)
            .ToListAsync(cancellationToken);

        var userMapping = mappingRecords.FirstOrDefault(r =>
            r.Fields.TryGetValue("userName", out var mappedUser) &&
            (string.Equals(mappedUser.Trim(), username, StringComparison.OrdinalIgnoreCase) ||
             (!string.IsNullOrWhiteSpace(displayName) &&
              string.Equals(mappedUser.Trim(), displayName, StringComparison.OrdinalIgnoreCase))));

        if (userMapping is not null)
        {
            var accessMode = userMapping.Fields.GetValueOrDefault("accessMode", string.Empty);
            var canViewAll = string.Equals(accessMode, "All Branches", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(userMapping.Fields.GetValueOrDefault("canViewConsolidated", "false"), "true", StringComparison.OrdinalIgnoreCase);
            if (canViewAll)
            {
                return (true, requestedBranch);
            }

            var allowed = userMapping.Fields.GetValueOrDefault("allowedBranches", string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (allowed.Count > 0)
            {
                if (string.IsNullOrWhiteSpace(requestedBranch) || requestedBranch.Equals("ALL", StringComparison.OrdinalIgnoreCase))
                {
                    return (true, allowed.First());
                }
                return allowed.Contains(requestedBranch.Trim())
                    ? (true, requestedBranch.Trim())
                    : (false, null);
            }
        }

        var assignedBranch = user.FindFirstValue("branchCode")?.Trim();
        if (!string.IsNullOrWhiteSpace(assignedBranch))
        {
            if (string.IsNullOrWhiteSpace(requestedBranch) || requestedBranch.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            {
                return (true, assignedBranch);
            }
            return string.Equals(requestedBranch.Trim(), assignedBranch, StringComparison.OrdinalIgnoreCase)
                ? (true, assignedBranch)
                : (false, null);
        }

        return (true, requestedBranch);
    }
}

public static class SecurityAuditLogger
{
    public static Task WriteAsync(
        IMongoDatabase database,
        string userName,
        string eventType,
        string status,
        string details,
        string branchCode = "ALL",
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        return database.GetCollection<ErpRecord>("erpRecords").InsertOneAsync(
            new ErpRecord
            {
                ModuleId = "security-audit-logs",
                BranchCode = string.IsNullOrWhiteSpace(branchCode) ? "ALL" : branchCode,
                Title = $"{eventType}: {userName}",
                Status = status,
                Fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["timestamp"] = now.ToString("yyyy-MM-dd HH:mm:ss 'UTC'"),
                    ["userName"] = string.IsNullOrWhiteSpace(userName) ? "System" : userName,
                    ["eventType"] = eventType,
                    ["branchIp"] = string.IsNullOrWhiteSpace(branchCode) ? "ALL" : branchCode,
                    ["status"] = status,
                    ["details"] = details
                },
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            },
            cancellationToken: cancellationToken);
    }
}
