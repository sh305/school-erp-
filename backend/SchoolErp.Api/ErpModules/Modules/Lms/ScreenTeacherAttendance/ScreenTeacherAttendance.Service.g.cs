// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("teacher-attendance")]
public sealed class ScreenTeacherAttendanceService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherAttendanceModel>(database, "teacher-attendance"), IScreenTeacherAttendanceService
{
}