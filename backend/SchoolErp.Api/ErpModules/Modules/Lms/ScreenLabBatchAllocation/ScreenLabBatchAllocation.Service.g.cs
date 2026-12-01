// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("lab-batch-allocation")]
public sealed class ScreenLabBatchAllocationService(IMongoDatabase database)
    : ErpScreenService<ScreenLabBatchAllocationModel>(database, "lab-batch-allocation"), IScreenLabBatchAllocationService
{
}