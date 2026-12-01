// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("statutory-contributions")]
public sealed class ScreenStatutoryContributionsService(IMongoDatabase database)
    : ErpScreenService<ScreenStatutoryContributionsModel>(database, "statutory-contributions"), IScreenStatutoryContributionsService
{
}