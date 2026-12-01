// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("student-subject-attendance-report")]
public sealed class ScreenStudentSubjectAttendanceReportService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentSubjectAttendanceReportModel>(database, "student-subject-attendance-report"), IScreenStudentSubjectAttendanceReportService
{
}