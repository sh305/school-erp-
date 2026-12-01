// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using Microsoft.AspNetCore.Routing;

public static class ScreenLabBatchAllocationEndpoints
{
    public static void Map(IEndpointRouteBuilder endpoints) =>
        ErpScreenEndpointMapper.MapScreen(
            endpoints,
            "lab-batch-allocation",
            typeof(ScreenLabBatchAllocationService));
}