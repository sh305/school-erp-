// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("daily-classes")]
public sealed class ScreenDailyClassesService(IMongoDatabase database)
    : ErpScreenService<ScreenDailyClassesModel>(database, "daily-classes"), IScreenDailyClassesService
{
}