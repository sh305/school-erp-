// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("visitor-management")]
public sealed class ScreenVisitorManagementService(IMongoDatabase database)
    : ErpScreenService<ScreenVisitorManagementModel>(database, "visitor-management"), IScreenVisitorManagementService
{
}