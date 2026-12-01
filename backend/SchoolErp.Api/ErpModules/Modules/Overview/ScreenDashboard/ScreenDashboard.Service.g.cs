// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("dashboard")]
public sealed class ScreenDashboardService(IMongoDatabase database)
    : ErpScreenService<ScreenDashboardModel>(database, "dashboard"), IScreenDashboardService
{
}