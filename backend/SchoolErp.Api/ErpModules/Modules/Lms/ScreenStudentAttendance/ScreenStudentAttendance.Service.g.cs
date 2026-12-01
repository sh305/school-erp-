// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("student-attendance")]
public sealed class ScreenStudentAttendanceService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentAttendanceModel>(database, "student-attendance"), IScreenStudentAttendanceService
{
}