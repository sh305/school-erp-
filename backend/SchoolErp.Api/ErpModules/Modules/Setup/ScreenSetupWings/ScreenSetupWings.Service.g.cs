// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("setup-wings")]
public sealed class ScreenSetupWingsService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupWingsModel>(database, "setup-wings"), IScreenSetupWingsService
{
}