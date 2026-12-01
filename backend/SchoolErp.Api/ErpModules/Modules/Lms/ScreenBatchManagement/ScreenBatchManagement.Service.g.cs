// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("batch-management")]
public sealed class ScreenBatchManagementService(IMongoDatabase database)
    : ErpScreenService<ScreenBatchManagementModel>(database, "batch-management"), IScreenBatchManagementService
{
}