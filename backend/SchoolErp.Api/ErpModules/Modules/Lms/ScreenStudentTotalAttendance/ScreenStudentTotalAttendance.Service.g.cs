// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("student-total-attendance")]
public sealed class ScreenStudentTotalAttendanceService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentTotalAttendanceModel>(database, "student-total-attendance"), IScreenStudentTotalAttendanceService
{
}