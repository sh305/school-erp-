// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using Microsoft.AspNetCore.Routing;

public static class ScreenHrmsVerifyTeachersEndpoints
{
    public static void Map(IEndpointRouteBuilder endpoints) =>
        ErpScreenEndpointMapper.MapScreen(
            endpoints,
            "hrms-verify-teachers",
            typeof(ScreenHrmsVerifyTeachersService));
}