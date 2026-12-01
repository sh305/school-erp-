// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("teacher-periods")]
public sealed class ScreenTeacherPeriodsService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherPeriodsModel>(database, "teacher-periods"), IScreenTeacherPeriodsService
{
}