// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("student-dashboard")]
public sealed class ScreenStudentDashboardService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentDashboardModel>(database, "student-dashboard"), IScreenStudentDashboardService
{
}