// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("period-extension")]
public sealed class ScreenPeriodExtensionService(IMongoDatabase database)
    : ErpScreenService<ScreenPeriodExtensionModel>(database, "period-extension"), IScreenPeriodExtensionService
{
}