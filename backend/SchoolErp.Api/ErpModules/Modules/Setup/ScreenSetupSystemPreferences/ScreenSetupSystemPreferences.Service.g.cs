// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("setup-system-preferences")]
public sealed class ScreenSetupSystemPreferencesService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupSystemPreferencesModel>(database, "setup-system-preferences"), IScreenSetupSystemPreferencesService
{
}