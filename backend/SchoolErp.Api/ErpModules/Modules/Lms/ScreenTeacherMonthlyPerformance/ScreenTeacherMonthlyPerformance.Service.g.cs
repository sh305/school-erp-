// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("teacher-monthly-performance")]
public sealed class ScreenTeacherMonthlyPerformanceService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherMonthlyPerformanceModel>(database, "teacher-monthly-performance"), IScreenTeacherMonthlyPerformanceService
{
}