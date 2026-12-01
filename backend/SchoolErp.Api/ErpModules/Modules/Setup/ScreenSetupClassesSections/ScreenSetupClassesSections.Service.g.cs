// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("setup-classes-sections")]
public sealed class ScreenSetupClassesSectionsService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupClassesSectionsModel>(database, "setup-classes-sections"), IScreenSetupClassesSectionsService
{
}