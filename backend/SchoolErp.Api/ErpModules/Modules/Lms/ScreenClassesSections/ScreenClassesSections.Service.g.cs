// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("classes-sections")]
public sealed class ScreenClassesSectionsService(IMongoDatabase database)
    : ErpScreenService<ScreenClassesSectionsModel>(database, "classes-sections"), IScreenClassesSectionsService
{
}