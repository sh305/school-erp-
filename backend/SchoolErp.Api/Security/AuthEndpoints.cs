using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

public static class AuthEndpoints
{
    /// <summary>Maps account sign-in, session, and administrator account provisioning endpoints.</summary>
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/auth/login", async Task<IResult> (
            LoginRequest request,
            IAccountService accounts,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                return Results.BadRequest(new { message = "Username and password are required." });
            }

            var response = await accounts.LoginAsync(request, cancellationToken);
            return response is null
                ? Results.Unauthorized()
                : Results.Ok(response);
        })
            .AllowAnonymous()
            .WithName("Login")
            .WithSummary("Sign in and create a revocable bearer session.")
            .Produces<LoginResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized);

        endpoints.MapGet("/api/auth/me", (ClaimsPrincipal user) =>
                Results.Ok(new AccountResponse(
                    user.FindFirstValue(ClaimTypes.NameIdentifier)!,
                    user.Identity?.Name ?? string.Empty,
                    user.FindFirstValue("displayName") ?? string.Empty,
                    user.FindFirstValue(ClaimTypes.Role) ?? string.Empty,
                    NullIfEmpty(user.FindFirstValue("grade")),
                    NullIfEmpty(user.FindFirstValue("section")),
                    NullIfEmpty(user.FindFirstValue("branchCode")))))
            .WithName("GetCurrentAccount")
            .WithSummary("Get the signed-in account.")
            .Produces<AccountResponse>()
            .RequireAuthorization();

        endpoints.MapGet("/api/auth/accounts", async (
            IAccountService accounts,
            CancellationToken cancellationToken) =>
                Results.Ok(await accounts.ListAsync(cancellationToken)))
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
            var allowedRoles = new[] { "Principal", "Teacher", "Student", "OfficeStaff", "Librarian", "Accountant" };
            if (string.IsNullOrWhiteSpace(request.Username) ||
                request.Username.Trim().Length > 80 ||
                string.IsNullOrWhiteSpace(request.DisplayName) ||
                request.DisplayName.Trim().Length > 120 ||
                !allowedRoles.Contains(request.Role, StringComparer.Ordinal) ||
                !AccountService.IsValidPassword(request.Password))
            {
                return Results.BadRequest(new
                {
                    message = "Provide a username, display name, valid school role, and a password of at least 12 characters containing letters and numbers."
                });
            }

            if ((request.Role is "Student" or "Teacher") &&
                (string.IsNullOrWhiteSpace(request.Grade) || string.IsNullOrWhiteSpace(request.Section)))
            {
                return Results.BadRequest(new { message = "Student and teacher accounts require a grade and section." });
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

        return endpoints;
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;
}
