// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("setup-numbering")]
public sealed class ScreenSetupNumberingService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupNumberingModel>(database, "setup-numbering"), IScreenSetupNumberingService
{
}