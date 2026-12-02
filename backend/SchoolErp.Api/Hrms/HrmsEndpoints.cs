using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public static class HrmsEndpoints
{
    /// <summary>Maps authenticated HRMS, attendance, leave, and student-support endpoints.</summary>
    public static IEndpointRouteBuilder MapHrmsEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/hrms/geofence", async (
            string? branch,
            HttpContext httpContext,
            ClaimsPrincipal user,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            var requestedBranch = branch ?? httpContext.Request.Headers["X-Branch-Code"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(requestedBranch) && !IsAdministrator(user))
            {
                requestedBranch = user.FindFirstValue("branchCode");
            }
            var value = await hrms.GetGeofenceAsync(cancellationToken, requestedBranch);
            return value is null ? Results.NotFound() : Results.Ok(value);
        })
            .WithName("GetSchoolGeofence")
            .WithSummary("Get the current school or branch attendance boundary.")
            .Produces<GeofenceResponse>()
            .Produces(StatusCodes.Status404NotFound);

        endpoints.MapGet("/api/hrms/geofences", async (IHrmsService hrms, CancellationToken cancellationToken) =>
                Results.Ok(await hrms.GetGeofencesAsync(cancellationToken)))
            .WithName("ListSchoolGeofences")
            .WithSummary("List all configured school and branch geofences.")
            .Produces<IReadOnlyList<GeofenceResponse>>()
            .RequireAuthorization("SchoolAdministrators");

        endpoints.MapPut("/api/hrms/geofence", async (
            HttpContext httpContext,
            GeofenceRequest request,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            if (!double.IsFinite(request.Latitude) || request.Latitude is < -90 or > 90 ||
                !double.IsFinite(request.Longitude) || request.Longitude is < -180 or > 180 ||
                !double.IsFinite(request.RadiusMeters) || request.RadiusMeters is < 30 or > 3000)
            {
                return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid school boundary",
                    detail: "Use valid coordinates and a radius from 30 to 3,000 metres.");
            }
            var branchCode = request.BranchCode ?? httpContext.Request.Headers["X-Branch-Code"].FirstOrDefault();
            return Results.Ok(await hrms.SaveGeofenceAsync(request with { BranchCode = branchCode }, cancellationToken));
        })
            .WithName("SaveSchoolGeofence")
            .WithSummary("Set the school or branch geofence used by server-side attendance checks.")
            .Produces<GeofenceResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .RequireAuthorization("SchoolAdministrators");

        endpoints.MapGet("/api/hrms/attendance-policy", async (IHrmsService hrms, CancellationToken cancellationToken) =>
                Results.Ok(await hrms.GetPolicyAsync(cancellationToken)))
            .WithName("GetAttendancePolicy")
            .WithSummary("Get school start time and late grace minutes.")
            .Produces<AttendancePolicyResponse>();

        endpoints.MapPut("/api/hrms/attendance-policy", async (
            AttendancePolicyRequest request,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            var policy = await hrms.SavePolicyAsync(request, cancellationToken);
            return policy is null
                ? Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid attendance policy")
                : Results.Ok(policy);
        })
            .WithName("SaveAttendancePolicy")
            .WithSummary("Save the school attendance start time and grace period.")
            .Produces<AttendancePolicyResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .RequireAuthorization("SchoolAdministrators");

        endpoints.MapGet("/api/hrms/profile", async (
            ClaimsPrincipal user,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            if (!user.IsInRole("Teacher"))
            {
                return Results.Forbid();
            }
            var profile = await hrms.GetProfileAsync(AccountId(user), cancellationToken);
            return profile is null ? Results.NotFound() : Results.Ok(profile);
        })
            .WithName("GetMyTeacherProfile")
            .WithSummary("Get the signed-in teacher's profile and approval status.")
            .Produces<TeacherProfileResponse>()
            .Produces(StatusCodes.Status404NotFound);

        endpoints.MapPost("/api/hrms/profile", async Task<IResult> (
            HttpContext httpContext,
            [FromForm] string name,
            [FromForm] string fatherName,
            [FromForm] string motherName,
            [FromForm] string gender,
            [FromForm] string email,
            [FromForm] string address,
            [FromForm] string idProofType,
            [FromForm] string idProofNumber,
            [FromForm] IFormFile photo,
            [FromForm] IFormFile idProof,
            ClaimsPrincipal user,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            if (!user.IsInRole("Teacher"))
            {
                return Results.Forbid();
            }
            var branchCode = user.FindFirstValue("branchCode") ?? httpContext.Request.Headers["X-Branch-Code"].FirstOrDefault();
            var result = await hrms.SubmitProfileAsync(
                AccountId(user), name, fatherName, motherName, gender, email, address, idProofType, idProofNumber, photo, idProof, branchCode, cancellationToken);
            return ToResult(result, "/api/hrms/profile");
        })
            .DisableAntiforgery()
            .WithName("SubmitTeacherProfile")
            .WithSummary("Submit teacher profile details, photo, and ID proof for principal approval.")
            .Produces<TeacherProfileResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        endpoints.MapGet("/api/hrms/profiles", async Task<IResult> (
            string? branch,
            HttpContext httpContext,
            ClaimsPrincipal user,
            MongoDB.Driver.IMongoDatabase database,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            var allowed = user.IsInRole("SuperAdmin") ||
                          await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "employees", "canView", cancellationToken) ||
                          await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "user-accounts", "canView", cancellationToken);
            if (!allowed)
            {
                return Results.Forbid();
            }

            var requestedBranch = branch ?? httpContext.Request.Headers["X-Branch-Code"].FirstOrDefault();
            return Results.Ok(await hrms.GetAllProfilesAsync(requestedBranch, cancellationToken));
        })
            .WithName("ListAllStaffProfiles")
            .WithSummary("List all staff and teacher verification profiles.")
            .Produces<IReadOnlyList<TeacherProfileResponse>>()
            .Produces(StatusCodes.Status403Forbidden);

        endpoints.MapPost("/api/hrms/profiles/staff", async Task<IResult> (
            HttpContext httpContext,
            ClaimsPrincipal user,
            MongoDB.Driver.IMongoDatabase database,
            [FromForm] string username,
            [FromForm] string password,
            [FromForm] string role,
            [FromForm] string? grade,
            [FromForm] string? section,
            [FromForm] string name,
            [FromForm] string fatherName,
            [FromForm] string motherName,
            [FromForm] string gender,
            [FromForm] string email,
            [FromForm] string address,
            [FromForm] string idProofType,
            [FromForm] string idProofNumber,
            [FromForm] IFormFile photo,
            [FromForm] IFormFile idProof,
            [FromForm] string? branchCode,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            var allowed = user.IsInRole("SuperAdmin") ||
                          await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "employees", "canCreate", cancellationToken) ||
                          await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "user-accounts", "canCreate", cancellationToken);
            if (!allowed)
            {
                return Results.Forbid();
            }

            var effectiveBranch = !string.IsNullOrWhiteSpace(branchCode)
                ? branchCode
                : httpContext.Request.Headers["X-Branch-Code"].FirstOrDefault();
            var result = await hrms.CreateStaffProfileAsync(
                username, password, role, grade, section, name, fatherName, motherName, gender, email, address, idProofType, idProofNumber, photo, idProof, effectiveBranch, cancellationToken);
            if (result.Value is not null)
            {
                await SecurityAuditLogger.WriteAsync(
                    database,
                    user.Identity?.Name ?? "Administrator",
                    "User Created",
                    "Pending Approval",
                    $"Created @{result.Value.Username} ({result.Value.Role}).",
                    result.Value.BranchCode ?? "ALL",
                    cancellationToken);
            }
            return ToResult(result, "/api/hrms/profiles");
        })
            .DisableAntiforgery()
            .WithName("CreateStaffProfileForApproval")
            .WithSummary("Create a staff/user profile with login credentials and send to the principal for approval.")
            .Produces<TeacherProfileResponse>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        endpoints.MapPut("/api/hrms/profiles/staff/{accountId}", async Task<IResult> (
            string accountId,
            ClaimsPrincipal user,
            MongoDB.Driver.IMongoDatabase database,
            [FromForm] string username,
            [FromForm] string? password,
            [FromForm] string role,
            [FromForm] string? grade,
            [FromForm] string? section,
            [FromForm] string name,
            [FromForm] string fatherName,
            [FromForm] string motherName,
            [FromForm] string gender,
            [FromForm] string email,
            [FromForm] string address,
            [FromForm] string idProofType,
            [FromForm] string idProofNumber,
            [FromForm] IFormFile? photo,
            [FromForm] IFormFile? idProof,
            [FromForm] string? branchCode,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            var allowed = user.IsInRole("SuperAdmin") ||
                          await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "employees", "canEdit", cancellationToken) ||
                          await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "user-accounts", "canEdit", cancellationToken);
            if (!allowed)
            {
                return Results.Forbid();
            }

            var result = await hrms.UpdateStaffProfileAsync(
                accountId, username, password, role, grade, section, name, fatherName, motherName, gender, email, address, idProofType, idProofNumber, photo, idProof, cancellationToken, branchCode);
            if (result.Value is not null)
            {
                await SecurityAuditLogger.WriteAsync(
                    database,
                    user.Identity?.Name ?? "Administrator",
                    "User Updated",
                    "Updated",
                    $"Updated @{result.Value.Username} ({result.Value.Role}).",
                    result.Value.BranchCode ?? "ALL",
                    cancellationToken);
            }
            return result.Value is null
                ? Results.Problem(statusCode: result.StatusCode, title: result.Message ?? "Request rejected.")
                : Results.Ok(result.Value);
        })
            .DisableAntiforgery()
            .WithName("UpdateStaffProfile")
            .WithSummary("Update a staff/user profile and login account details.")
            .Produces<TeacherProfileResponse>()
            .Produces(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        endpoints.MapGet("/api/hrms/profiles/pending", async Task<IResult> (
            ClaimsPrincipal user,
            MongoDB.Driver.IMongoDatabase database,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            var allowed = user.IsInRole("SuperAdmin") ||
                          await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "hrms-verify-teachers", "canView", cancellationToken);
            if (!allowed)
            {
                return Results.Forbid();
            }
            return Results.Ok(await hrms.GetPendingProfilesAsync(cancellationToken));
        })
            .WithName("ListPendingTeacherProfiles")
            .WithSummary("List profiles waiting for principal review.")
            .Produces<IReadOnlyList<TeacherProfileResponse>>()
            .Produces(StatusCodes.Status403Forbidden)
            .RequireAuthorization();

        endpoints.MapPatch("/api/hrms/profiles/{accountId}/review", async Task<IResult> (
            string accountId,
            ReviewDecisionRequest request,
            ClaimsPrincipal user,
            MongoDB.Driver.IMongoDatabase database,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            var allowed = user.IsInRole("SuperAdmin") ||
                          await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "hrms-verify-teachers", "canApprove", cancellationToken);
            if (!allowed)
            {
                return Results.Forbid();
            }
            if (request.Decision is not ("Approved" or "Rejected") || request.Note?.Length > 500)
            {
                return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Choose Approved or Rejected and keep the note under 500 characters.");
            }
            var profile = await hrms.ReviewProfileAsync(accountId, AccountId(user), request, cancellationToken);
            if (profile is null)
            {
                return Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Pending profile not found or decision is invalid.");
            }
            await SecurityAuditLogger.WriteAsync(
                database,
                user.Identity?.Name ?? "Principal",
                "Profile Review",
                request.Decision,
                $"{request.Decision} profile of {profile.Name} (@{profile.Username}).",
                profile.BranchCode ?? "ALL",
                cancellationToken);
            return Results.Ok(profile);
        })
            .WithName("ReviewTeacherProfile")
            .WithSummary("Approve or reject a pending teacher profile.")
            .Produces<TeacherProfileResponse>()
            .Produces(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .RequireAuthorization();

        endpoints.MapGet("/api/hrms/profile-files/{fileId}", async (
            string fileId,
            ClaimsPrincipal user,
            MongoDB.Driver.IMongoDatabase database,
            IHrmsService hrms,
            HttpContext httpContext,
            CancellationToken cancellationToken) =>
        {
            var canReadAll = user.IsInRole("SuperAdmin") ||
                             await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "employees", "canView", cancellationToken) ||
                             await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "user-accounts", "canView", cancellationToken) ||
                             await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, "hrms-verify-teachers", "canView", cancellationToken);
            var file = await hrms.GetProfileFileAsync(
                fileId, AccountId(user), canReadAll, cancellationToken);
            if (file is null)
            {
                return Results.NotFound();
            }
            httpContext.Response.Headers.CacheControl = "no-store, private";
            return Results.Stream(file.Stream, file.ContentType, enableRangeProcessing: false);
        })
            .WithName("GetTeacherProfileDocument")
            .WithSummary("Download a teacher's profile photo or ID proof with account-based access checks.")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        endpoints.MapGet("/api/hrms/dashboard", async (
            string? branch,
            HttpContext httpContext,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            var requestedBranch = branch ?? httpContext.Request.Headers["X-Branch-Code"].FirstOrDefault();
            return Results.Ok(await hrms.GetDashboardAsync(requestedBranch, cancellationToken));
        })
            .WithName("GetHrmsDashboard")
            .WithSummary("Get today's HRMS punch, present, absent, and late summary with 7-day trend.")
            .Produces<HrmsDashboardResponse>()
            .RequireAuthorization("SchoolAdministrators");

        endpoints.MapGet("/api/hrms/attendance", async (
            string? accountId,
            string? fromDate,
            string? toDate,
            ClaimsPrincipal user,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            if (!IsAdministrator(user) && !user.IsInRole("Teacher"))
            {
                return Results.Forbid();
            }
            if (!ValidDateRange(fromDate, toDate))
            {
                return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Dates must use YYYY-MM-DD.");
            }
            var targetAccountId = IsAdministrator(user) ? accountId : AccountId(user);
            return Results.Ok(await hrms.GetAttendanceAsync(
                targetAccountId, fromDate, toDate, cancellationToken));
        })
            .WithName("GetTeacherAttendance")
            .WithSummary("Search attendance; teachers see only their own records and principals can filter by employee.")
            .Produces<IReadOnlyList<AttendanceResponse>>()
            .ProducesProblem(StatusCodes.Status400BadRequest);

        endpoints.MapGet("/api/hrms/attendance/history", async (
            string? accountId,
            string? fromDate,
            string? toDate,
            int? page,
            int? pageSize,
            string? branch,
            HttpContext httpContext,
            ClaimsPrincipal user,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            if (!IsAdministrator(user) && !user.IsInRole("Teacher"))
            {
                return Results.Forbid();
            }
            if (!ValidDateRange(fromDate, toDate))
            {
                return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Dates must use YYYY-MM-DD.");
            }
            var targetAccountId = IsAdministrator(user) ? accountId : AccountId(user);
            var requestedBranch = IsAdministrator(user)
                ? (branch ?? httpContext.Request.Headers["X-Branch-Code"].FirstOrDefault())
                : null;
            return Results.Ok(await hrms.GetAttendanceHistoryAsync(
                targetAccountId,
                fromDate,
                toDate,
                page ?? 1,
                pageSize ?? 10,
                requestedBranch,
                cancellationToken));
        })
            .WithName("GetAttendanceHistoryPaged")
            .WithSummary("Get paginated attendance history with employee and date range filters.")
            .Produces<PagedAttendanceResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest);

        endpoints.MapPost("/api/hrms/attendance/check-in", async Task<IResult> (
            [FromForm] double latitude,
            [FromForm] double longitude,
            [FromForm] IFormFile photo,
            ClaimsPrincipal user,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            if (!user.IsInRole("Teacher"))
            {
                return Results.Forbid();
            }
            var result = await hrms.CheckInAsync(
                AccountId(user), DisplayName(user), latitude, longitude, photo, cancellationToken,
                user.FindFirstValue("branchCode"));
            return ToResult(result, "/api/hrms/attendance");
        })
            .DisableAntiforgery()
            .WithName("TeacherCheckIn")
            .WithSummary("Record a teacher check-in after server-side geofence and profile approval checks.")
            .Produces<AttendanceResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict);

        endpoints.MapPost("/api/hrms/attendance/check-out", async (
            CheckOutRequest request,
            ClaimsPrincipal user,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            if (!user.IsInRole("Teacher"))
            {
                return Results.Forbid();
            }
            var result = await hrms.CheckOutAsync(
                AccountId(user), request.Latitude, request.Longitude, cancellationToken,
                user.FindFirstValue("branchCode"));
            return ToResult(result, "/api/hrms/attendance");
        })
            .WithName("TeacherCheckOut")
            .WithSummary("Record a teacher check-out inside the active school boundary.")
            .Produces<AttendanceResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        endpoints.MapGet("/api/hrms/leaves", async (
            ClaimsPrincipal user,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            if (!IsAdministrator(user) && !user.IsInRole("Teacher"))
            {
                return Results.Forbid();
            }
            return Results.Ok(await hrms.GetLeavesAsync(
                IsAdministrator(user) ? null : AccountId(user), cancellationToken));
        })
            .WithName("ListTeacherLeaveRequests")
            .WithSummary("List leave requests; teachers see their own and principals see all.")
            .Produces<IReadOnlyList<LeaveResponse>>();

        endpoints.MapPost("/api/hrms/leaves", async Task<IResult> (
            CreateLeaveRequest request,
            ClaimsPrincipal user,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            if (!user.IsInRole("Teacher"))
            {
                return Results.Forbid();
            }
            var result = await hrms.CreateLeaveAsync(
                AccountId(user), DisplayName(user), request, cancellationToken);
            return ToResult(result, "/api/hrms/leaves");
        })
            .WithName("CreateTeacherLeaveRequest")
            .WithSummary("Submit a teacher leave application for principal review.")
            .Produces<LeaveResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        endpoints.MapPatch("/api/hrms/leaves/{leaveId}/review", async (
            string leaveId,
            ReviewDecisionRequest request,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            if (request.Decision is not ("Approved" or "Rejected") || request.Note?.Length > 500)
            {
                return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Choose Approved or Rejected and keep the note under 500 characters.");
            }
            var leave = await hrms.ReviewLeaveAsync(leaveId, request, cancellationToken);
            return leave is null ? Results.NotFound() : Results.Ok(leave);
        })
            .WithName("ReviewTeacherLeave")
            .WithSummary("Approve or reject a pending teacher leave request.")
            .Produces<LeaveResponse>()
            .Produces(StatusCodes.Status404NotFound)
            .RequireAuthorization("SchoolAdministrators");

        endpoints.MapGet("/api/hrms/doubts", async (
            ClaimsPrincipal user,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            if (user.IsInRole("Student"))
            {
                return Results.Ok(await hrms.GetDoubtsAsync(AccountId(user), null, null, cancellationToken));
            }
            if (IsAdministrator(user))
            {
                return Results.Ok(await hrms.GetDoubtsAsync(null, null, null, cancellationToken));
            }
            if (user.IsInRole("Teacher"))
            {
                var grade = UserField(user, "grade");
                var section = UserField(user, "section");
                if (grade is null || section is null)
                {
                    return Results.Forbid();
                }
                return Results.Ok(await hrms.GetDoubtsAsync(null, grade, section, cancellationToken));
            }
            return Results.Forbid();
        })
            .WithName("ListStudentDoubts")
            .WithSummary("List a student's own doubts or the teaching team's assigned-class questions.")
            .Produces<IReadOnlyList<DoubtResponse>>();

        endpoints.MapPost("/api/hrms/doubts", async Task<IResult> (
            CreateDoubtRequest request,
            ClaimsPrincipal user,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            if (!user.IsInRole("Student"))
            {
                return Results.Forbid();
            }
            var result = await hrms.CreateDoubtAsync(
                AccountId(user), DisplayName(user), UserField(user, "grade") ?? "", UserField(user, "section") ?? "",
                request, cancellationToken);
            return ToResult(result, "/api/hrms/doubts");
        })
            .WithName("CreateStudentDoubt")
            .WithSummary("Send a question from a student to the teaching team.")
            .Produces<DoubtResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        endpoints.MapPost("/api/hrms/doubts/{doubtId}/reply", async (
            string doubtId,
            ReplyDoubtRequest request,
            ClaimsPrincipal user,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            if (!user.IsInRole("Teacher") && !IsAdministrator(user))
            {
                return Results.Forbid();
            }
            if (user.IsInRole("Teacher") &&
                (UserField(user, "grade") is null || UserField(user, "section") is null))
            {
                return Results.Forbid();
            }
            var doubt = await hrms.ReplyToDoubtAsync(
                doubtId,
                AccountId(user),
                IsAdministrator(user) ? null : UserField(user, "grade"),
                IsAdministrator(user) ? null : UserField(user, "section"),
                request,
                cancellationToken);
            return doubt is null ? Results.NotFound() : Results.Ok(doubt);
        })
            .WithName("ReplyToStudentDoubt")
            .WithSummary("Reply to a student doubt.")
            .Produces<DoubtResponse>()
            .Produces(StatusCodes.Status404NotFound);

        endpoints.MapGet("/api/hrms/payroll/summary", async (
            string month,
            string accountId,
            decimal monthlySalary,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            var summary = await hrms.GetPayrollSummaryAsync(month, accountId, monthlySalary, cancellationToken);
            return summary is null
                ? Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Choose an active teacher, a valid month, and a non-negative salary.")
                : Results.Ok(summary);
        })
            .WithName("GetPayrollSummary")
            .WithSummary("Generate attendance and late totals with no automatic salary deductions.")
            .Produces<PayrollSummaryResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .RequireAuthorization("SchoolAdministrators");

        endpoints.MapGet("/api/hrms/notifications", async (IHrmsService hrms, CancellationToken cancellationToken) =>
                Results.Ok(await hrms.GetNotificationsAsync(cancellationToken)))
            .WithName("ListSchoolNotifications")
            .WithSummary("List pending in-app notifications for the school administration.")
            .Produces<IReadOnlyList<SchoolNotificationResponse>>()
            .RequireAuthorization("SchoolAdministrators");

        endpoints.MapPatch("/api/hrms/notifications/{notificationId}/read", async (
            string notificationId,
            IHrmsService hrms,
            CancellationToken cancellationToken) =>
        {
            return await hrms.MarkNotificationReadAsync(notificationId, cancellationToken)
                ? Results.NoContent()
                : Results.NotFound();
        })
            .WithName("MarkSchoolNotificationRead")
            .WithSummary("Mark a pending in-app notification as read.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .RequireAuthorization("SchoolAdministrators");

        return endpoints;
    }

    private static IResult ToResult<T>(HrmsResult<T> result, string location)
    {
        if (result.StatusCode == StatusCodes.Status201Created)
        {
            return Results.Created(location, result.Value);
        }
        if (result.StatusCode == StatusCodes.Status200OK)
        {
            return Results.Ok(result.Value);
        }
        return Results.Problem(statusCode: result.StatusCode, title: result.Message);
    }

    private static bool ValidDateRange(string? fromDate, string? toDate)
    {
        var validFrom = fromDate is null || DateOnly.TryParseExact(fromDate, "yyyy-MM-dd", out _);
        var validTo = toDate is null || DateOnly.TryParseExact(toDate, "yyyy-MM-dd", out _);
        return validFrom && validTo && (fromDate is null || toDate is null || string.CompareOrdinal(fromDate, toDate) <= 0);
    }

    private static bool IsAdministrator(ClaimsPrincipal user) =>
        user.IsInRole("SuperAdmin") || user.IsInRole("Principal");

    private static string AccountId(ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    private static string DisplayName(ClaimsPrincipal user) =>
        user.FindFirstValue("displayName") ?? user.Identity?.Name ?? string.Empty;

    private static string? UserField(ClaimsPrincipal user, string name)
    {
        var value = user.FindFirstValue(name);
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
