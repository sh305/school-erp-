// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("applications")]
public sealed class ScreenApplicationsService(IMongoDatabase database)
    : ErpScreenService<ScreenApplicationsModel>(database, "applications"), IScreenApplicationsService
{
}