using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Driver;

public static class AuthEndpoints
{
    public static readonly string[] AllowedSchoolRoles =
    [
        "Principal",
        "Teacher",
        "Accountant",
        "Librarian",
        "Student",
        "HRMS",
        "LMS",
        "Transport",
        "OfficeStaff"
    ];

    /// <summary>Maps account sign-in, session, and administrator account provisioning endpoints.</summary>
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/auth/login", async Task<IResult> (
            HttpContext httpContext,
            LoginRequest request,
            IMongoDatabase database,
            IAccountService accounts,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                return Results.BadRequest(new { message = "Username and password are required." });
            }

            var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var attempt = await accounts.AttemptLoginAsync(request, cancellationToken);
            if (attempt.Deactivated)
            {
                await SecurityAuditLogger.WriteAsync(database, request.Username.Trim(), "Failed Login", "Deactivated", $"Deactivated sign-in attempt from {ip}.", ip, cancellationToken);
                return Results.Json(
                    new { message = "Your account has been deactivated. Please contact to administrator." },
                    statusCode: StatusCodes.Status403Forbidden);
            }
            if (attempt.PendingApproval)
            {
                await SecurityAuditLogger.WriteAsync(database, request.Username.Trim(), "Failed Login", "Pending Approval", $"Unapproved sign-in attempt from {ip}.", ip, cancellationToken);
                return Results.Json(
                    new { message = "Your account is waiting for Principal approval." },
                    statusCode: StatusCodes.Status403Forbidden);
            }
            if (attempt.Session is null)
            {
                await SecurityAuditLogger.WriteAsync(database, request.Username.Trim(), "Failed Login", "Failed", $"Invalid credentials from {ip}.", ip, cancellationToken);
                return Results.Unauthorized();
            }

            await SecurityAuditLogger.WriteAsync(database, attempt.Session.User.Username, "User Login", "Succeeded", $"Signed in ({attempt.Session.User.Role}) from {ip}.", attempt.Session.User.BranchCode ?? ip, cancellationToken);
            return Results.Ok(attempt.Session);
        })
            .AllowAnonymous()
            .RequireRateLimiting("AuthLoginLimiter")
            .WithName("Login")
            .WithSummary("Sign in and create a revocable bearer session.")
            .Produces<LoginResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

        endpoints.MapGet("/api/auth/me", (ClaimsPrincipal user) =>
                Results.Ok(new AccountResponse(
                    user.FindFirstValue(ClaimTypes.NameIdentifier)!,
                    user.Identity?.Name ?? string.Empty,
                    user.FindFirstValue("displayName") ?? string.Empty,
                    user.FindFirstValue(ClaimTypes.Role) ?? string.Empty,
                    NullIfEmpty(user.FindFirstValue("grade")),
                    NullIfEmpty(user.FindFirstValue("section")),
                    NullIfEmpty(user.FindFirstValue("branchCode")),
                    true)))
            .WithName("GetCurrentAccount")
            .WithSummary("Get the signed-in account.")
            .Produces<AccountResponse>()
            .RequireAuthorization();

        endpoints.MapGet("/api/auth/my-permissions", async (
            ClaimsPrincipal user,
            IMongoDatabase database,
            CancellationToken cancellationToken) =>
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var role = user.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
            var isUnrestricted = string.Equals(role, "SuperAdmin", StringComparison.Ordinal) ||
                                 string.Equals(role, "Principal", StringComparison.Ordinal);

            var records = await database.GetCollection<ErpRecord>("erpRecords")
                .Find(r => r.ModuleId == "role-menu-permissions")
                .Limit(2000)
                .ToListAsync(cancellationToken);

            var userRecords = records
                .Where(r => r.Fields.TryGetValue("userId", out var uid) &&
                            string.Equals(uid, userId, StringComparison.Ordinal))
                .Select(r => new
                {
                    permissionKey = r.Fields.GetValueOrDefault("permissionKey", string.Empty),
                    menuId = r.Fields.GetValueOrDefault("menuId", string.Empty),
                    moduleId = r.Fields.GetValueOrDefault("moduleId", string.Empty),
                    canView = r.Fields.GetValueOrDefault("canView", "false") == "true",
                    canCreate = r.Fields.GetValueOrDefault("canCreate", "false") == "true",
                    canEdit = r.Fields.GetValueOrDefault("canEdit", "false") == "true",
                    canDelete = r.Fields.GetValueOrDefault("canDelete", "false") == "true",
                    canExport = r.Fields.GetValueOrDefault("canExport", "false") == "true",
                    canApprove = r.Fields.GetValueOrDefault("canApprove", "false") == "true",
                })
                .ToArray();

            return Results.Ok(new
            {
                isUnrestricted,
                hasCustomPermissions = userRecords.Length > 0,
                role,
                permissions = userRecords
            });
        })
            .WithName("GetMyMenuPermissions")
            .WithSummary("Get menu permissions assigned to the signed-in user.")
            .RequireAuthorization();

        endpoints.MapGet("/api/auth/accounts", async (
            bool? activeOnly,
            IAccountService accounts,
            CancellationToken cancellationToken) =>
        {
            var list = await accounts.ListAsync(cancellationToken);
            if (activeOnly == true)
            {
                list = list.Where(a => a.IsActive && !a.IsDeactivated).ToArray();
            }
            return Results.Ok(list);
        })
            .WithName("ListSchoolAccounts")
            .WithSummary("List school accounts without exposing password data.")
            .Produces<IReadOnlyList<AccountResponse>>()
            .RequireAuthorization("SchoolAdministrators");

        endpoints.MapPost("/api/auth/logout", async Task<IResult> (
            HttpRequest request,
            IAccountService accounts,
            CancellationToken cancellationToken) =>
        {
            var token = request.Headers.Authorization.ToString()["Bearer ".Length..].Trim();
            await accounts.LogoutAsync(token, cancellationToken);
            return Results.NoContent();
        })
            .WithName("Logout")
            .WithSummary("Revoke the current bearer session.")
            .Produces(StatusCodes.Status204NoContent)
            .RequireAuthorization();

        endpoints.MapPost("/api/auth/accounts", async Task<IResult> (
            CreateAccountRequest request,
            IAccountService accounts,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.Username) ||
                request.Username.Trim().Length > 80 ||
                string.IsNullOrWhiteSpace(request.DisplayName) ||
                request.DisplayName.Trim().Length > 120 ||
                !AllowedSchoolRoles.Contains(request.Role, StringComparer.Ordinal) ||
                !AccountService.IsValidPassword(request.Password))
            {
                return Results.BadRequest(new
                {
                    message = "Provide a username, display name, valid school role, and a password of at least 12 characters containing letters and numbers."
                });
            }

            if (request.Role is "Student" &&
                (string.IsNullOrWhiteSpace(request.Grade) || string.IsNullOrWhiteSpace(request.Section)))
            {
                return Results.BadRequest(new { message = "Student accounts require a grade and section." });
            }

            var result = await accounts.CreateAsync(request, cancellationToken);
            return result.Conflict
                ? Results.Conflict(new { message = "That username is already in use." })
                : Results.Created($"/api/auth/accounts/{result.Account!.Id}", result.Account);
        })
            .WithName("CreateSchoolAccount")
            .WithSummary("Create a teacher, student, or school staff account.")
            .Produces<AccountResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .RequireAuthorization("SchoolAdministrators");

        endpoints.MapPatch("/api/auth/accounts/{accountId}/deactivate", async Task<IResult> (
            string accountId,
            SetDeactivatedRequest request,
            ClaimsPrincipal user,
            IMongoDatabase database,
            IAccountService accounts,
            CancellationToken cancellationToken) =>
        {
            var allowed = ErpRecordAuthorization.IsSchoolAdministrator(user) ||
                          await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "user-accounts", "canEdit", cancellationToken);
            if (!allowed)
            {
                return Results.Forbid();
            }

            var currentUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (request.IsDeactivated && string.Equals(accountId, currentUserId, StringComparison.Ordinal))
            {
                return Results.BadRequest(new { message = "You cannot deactivate your own active session account." });
            }

            var (updated, error, statusCode) = await accounts.SetDeactivatedAsync(accountId, request.IsDeactivated, cancellationToken);
            if (updated is null)
            {
                return Results.Json(new { message = error }, statusCode: statusCode);
            }
            await SecurityAuditLogger.WriteAsync(
                database,
                user.Identity?.Name ?? "Administrator",
                "Deactivate / Activate",
                request.IsDeactivated ? "Deactivated" : "Activated",
                $"{(request.IsDeactivated ? "Deactivated" : "Activated")} @{updated.Username} ({updated.Role}).",
                updated.BranchCode ?? "ALL",
                cancellationToken);
            return Results.Ok(updated);
        })
            .WithName("SetSchoolAccountDeactivated")
            .WithSummary("Block or unblock sign-in for a user account.")
            .Produces<AccountResponse>()
            .Produces(StatusCodes.Status403Forbidden);

        endpoints.MapGet("/api/auth/accounts/{accountId}/password", async Task<IResult> (
            string accountId,
            ClaimsPrincipal user,
            IMongoDatabase database,
            IAccountService accounts,
            CancellationToken cancellationToken) =>
        {
            var allowed = ErpRecordAuthorization.IsSchoolAdministrator(user) ||
                          await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "user-accounts", "canView", cancellationToken) ||
                          await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "employees", "canView", cancellationToken);
            if (!allowed)
            {
                return Results.Forbid();
            }

            var viewer = user.Identity?.Name ?? "Administrator";
            var (reveal, error, statusCode) = await accounts.RevealPasswordAsync(accountId, viewer, cancellationToken);
            return reveal is null
                ? Results.Json(new { message = error }, statusCode: statusCode)
                : Results.Ok(reveal);
        })
            .WithName("RevealSchoolAccountPassword")
            .WithSummary("Decrypt and return a user's stored password for administrator support, recording an audit log.")
            .Produces<RevealPasswordResponse>()
            .Produces(StatusCodes.Status403Forbidden);

        return endpoints;
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;
}
