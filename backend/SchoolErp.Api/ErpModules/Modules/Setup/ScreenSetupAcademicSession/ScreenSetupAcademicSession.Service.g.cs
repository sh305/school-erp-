// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("setup-academic-session")]
public sealed class ScreenSetupAcademicSessionService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupAcademicSessionModel>(database, "setup-academic-session"), IScreenSetupAcademicSessionService
{
}