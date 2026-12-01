// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("setup-subjects-streams")]
public sealed class ScreenSetupSubjectsStreamsService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupSubjectsStreamsModel>(database, "setup-subjects-streams"), IScreenSetupSubjectsStreamsService
{
}