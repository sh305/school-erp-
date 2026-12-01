// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("create-teacher")]
public sealed class ScreenCreateTeacherService(IMongoDatabase database)
    : ErpScreenService<ScreenCreateTeacherModel>(database, "create-teacher"), IScreenCreateTeacherService
{
}