// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("subjects")]
public sealed class ScreenSubjectsService(IMongoDatabase database)
    : ErpScreenService<ScreenSubjectsModel>(database, "subjects"), IScreenSubjectsService
{
}