// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using Microsoft.AspNetCore.Routing;

public static class ScreenHostelHouseMasterEndpoints
{
    public static void Map(IEndpointRouteBuilder endpoints) =>
        ErpScreenEndpointMapper.MapScreen(
            endpoints,
            "hostel-house-master",
            typeof(ScreenHostelHouseMasterService));
}