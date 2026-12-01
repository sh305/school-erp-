// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("reports")]
public sealed class ScreenReportsService(IMongoDatabase database)
    : ErpScreenService<ScreenReportsModel>(database, "reports"), IScreenReportsService
{
}