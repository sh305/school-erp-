using System.Security.Claims;
using MongoDB.Bson;
using MongoDB.Driver;

public static class ErpModuleEndpoints
{
    public static void MapErpModuleEndpoints(this WebApplication app) =>
        ErpScreenEndpointRegistry.MapAll(app);
}

public static class ErpScreenEndpointMapper
{
    public static void MapScreen(
        IEndpointRouteBuilder endpoints,
        string moduleId,
        Type serviceType)
    {
        var route = $"/api/erp/{moduleId}/records";

        endpoints.MapGet(route, async Task<IResult> (
            HttpContext httpContext,
            ClaimsPrincipal user,
            IMongoDatabase database,
            IServiceProvider services,
            CancellationToken cancellationToken) =>
        {
            if (!await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, moduleId, "canView", cancellationToken))
            {
                return Results.Forbid();
            }

            var (branchAllowed, branchCode) = await ErpRecordAuthorization.ResolveBranchScopeAsync(
                user, database, ReadBranchCode(httpContext), cancellationToken);
            if (!branchAllowed)
            {
                return Results.Forbid();
            }
            var service = (IErpScreenService)services.GetRequiredService(serviceType);
            var records = (await service.GetRecordsAsync(cancellationToken, branchCode)).ToList();
            if (!ErpRecordAuthorization.IsSchoolAdministrator(user) &&
                (user.IsInRole("Student") || user.IsInRole("Teacher")) &&
                moduleId.StartsWith("lms-", StringComparison.Ordinal))
            {
                var grade = user.FindFirstValue("grade");
                var section = user.FindFirstValue("section");
                if (!string.IsNullOrWhiteSpace(grade) && !string.IsNullOrWhiteSpace(section))
                {
                    records = records.Where(record =>
                        ErpRecordAuthorization.FieldMatches(record, "grade", grade) &&
                        ErpRecordAuthorization.FieldMatches(record, "section", section)).ToList();
                }
            }

            if (user.IsInRole("Student") && moduleId == "lms-quizzes")
            {
                foreach (var record in records)
                {
                    var answerKey = record.Fields.Keys.FirstOrDefault(
                        key => key.Equals("correctOption", StringComparison.OrdinalIgnoreCase));
                    if (answerKey is not null)
                    {
                        record.Fields.Remove(answerKey);
                    }
                }
            }

            return Results.Ok(records);
        })
        .WithName($"GetErpScreen_{moduleId}_Records")
        .WithSummary($"List records for the {moduleId} screen")
        .WithDescription($"Returns persisted records for the {moduleId} screen, subject to the caller's school role and class scope.")
        .Produces<IReadOnlyList<ErpRecord>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status403Forbidden);

        endpoints.MapPost(route, async Task<IResult> (
            HttpContext httpContext,
            SaveErpRecordRequest request,
            ClaimsPrincipal user,
            IMongoDatabase database,
            IServiceProvider services,
            CancellationToken cancellationToken) =>
        {
            if (!await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, moduleId, "canCreate", cancellationToken))
            {
                return Results.Forbid();
            }

            var (branchAllowed, effectiveBranch) = await ErpRecordAuthorization.ResolveBranchScopeAsync(
                user, database, ReadBranchCode(httpContext), cancellationToken);
            if (!branchAllowed)
            {
                return Results.Forbid();
            }

            var service = (IErpScreenService)services.GetRequiredService(serviceType);
            var result = await service.CreateAsync(request, user, cancellationToken, effectiveBranch);
            if (result.Status != ErpScreenMutationStatus.Succeeded)
            {
                return ToErrorResult(result);
            }

            var record = result.Record ??
                throw new InvalidOperationException("The ERP screen service returned a successful create without a record.");
            if (moduleId is "role-menu-permissions" or "user-branch-access")
            {
                await SecurityAuditLogger.WriteAsync(
                    database,
                    user.Identity?.Name ?? "Administrator",
                    moduleId == "role-menu-permissions" ? "Permission Change" : "Branch Mapping",
                    "Created",
                    $"{record.Title} updated for {record.Fields.GetValueOrDefault("username", record.Fields.GetValueOrDefault("userName", "user"))}.",
                    effectiveBranch ?? "ALL",
                    cancellationToken);
            }
            return Results.Created($"{route}/{record.Id}", record);
        })
        .WithName($"CreateErpScreen_{moduleId}_Record")
        .WithSummary($"Create a record for the {moduleId} screen")
        .WithDescription($"Validates the {moduleId} screen's typed fields before saving the record.")
        .Produces<ErpRecord>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status403Forbidden);

        endpoints.MapPut($"{route}/{{id}}", async Task<IResult> (
            HttpContext httpContext,
            string id,
            SaveErpRecordRequest request,
            ClaimsPrincipal user,
            IMongoDatabase database,
            IServiceProvider services,
            CancellationToken cancellationToken) =>
        {
            if (!await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, moduleId, "canEdit", cancellationToken))
            {
                return Results.Forbid();
            }

            var (branchAllowed, effectiveBranch) = await ErpRecordAuthorization.ResolveBranchScopeAsync(
                user, database, ReadBranchCode(httpContext), cancellationToken);
            if (!branchAllowed)
            {
                return Results.Forbid();
            }

            if (!ObjectId.TryParse(id, out _))
            {
                return Results.BadRequest(new { message = "A valid record ID is required." });
            }

            var service = (IErpScreenService)services.GetRequiredService(serviceType);
            var result = await service.UpdateAsync(id, request, user, cancellationToken, effectiveBranch);
            if (result.Status != ErpScreenMutationStatus.Succeeded)
            {
                return ToErrorResult(result);
            }

            var record = result.Record ??
                throw new InvalidOperationException("The ERP screen service returned a successful update without a record.");
            if (moduleId is "role-menu-permissions" or "user-branch-access")
            {
                await SecurityAuditLogger.WriteAsync(
                    database,
                    user.Identity?.Name ?? "Administrator",
                    moduleId == "role-menu-permissions" ? "Permission Change" : "Branch Mapping",
                    "Updated",
                    $"{record.Title} updated for {record.Fields.GetValueOrDefault("username", record.Fields.GetValueOrDefault("userName", "user"))}.",
                    effectiveBranch ?? "ALL",
                    cancellationToken);
            }
            return Results.Ok(record);
        })
        .WithName($"UpdateErpScreen_{moduleId}_Record")
        .WithSummary($"Update a record for the {moduleId} screen")
        .WithDescription($"Validates typed fields and updates only a record belonging to the {moduleId} screen.")
        .Produces<ErpRecord>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status404NotFound);

        endpoints.MapDelete($"{route}/{{id}}", async Task<IResult> (
            HttpContext httpContext,
            string id,
            ClaimsPrincipal user,
            IMongoDatabase database,
            IServiceProvider services,
            CancellationToken cancellationToken) =>
        {
            if (!await ErpRecordAuthorization.HasMenuPermissionAsync(user, database, moduleId, "canDelete", cancellationToken))
            {
                return Results.Forbid();
            }

            var (branchAllowed, _) = await ErpRecordAuthorization.ResolveBranchScopeAsync(
                user, database, ReadBranchCode(httpContext), cancellationToken);
            if (!branchAllowed)
            {
                return Results.Forbid();
            }

            if (!ObjectId.TryParse(id, out _))
            {
                return Results.BadRequest(new { message = "A valid record ID is required." });
            }

            var service = (IErpScreenService)services.GetRequiredService(serviceType);
            var result = await service.DeleteAsync(id, user, cancellationToken);
            if (result.Status != ErpScreenMutationStatus.Succeeded)
            {
                return ToErrorResult(result);
            }

            return Results.NoContent();
        })
        .WithName($"DeleteErpScreen_{moduleId}_Record")
        .WithSummary($"Delete a record for the {moduleId} screen")
        .WithDescription($"Deletes only a record belonging to the {moduleId} screen.")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status404NotFound);
    }

    private static string? ReadBranchCode(HttpContext httpContext) =>
        httpContext.Request.Headers["X-Branch-Code"].FirstOrDefault()
        ?? httpContext.Request.Query["branch"].FirstOrDefault();

    private static IResult ToErrorResult(ErpScreenMutationResult result) =>
        result.Status switch
        {
            ErpScreenMutationStatus.Invalid =>
                Results.BadRequest(new { message = result.Error ?? "The record is invalid." }),
            ErpScreenMutationStatus.NotFound => Results.NotFound(new { message = "Record not found." }),
            ErpScreenMutationStatus.Forbidden => Results.Forbid(),
            _ => throw new InvalidOperationException("A successful result cannot be mapped as an API error.")
        };
}
