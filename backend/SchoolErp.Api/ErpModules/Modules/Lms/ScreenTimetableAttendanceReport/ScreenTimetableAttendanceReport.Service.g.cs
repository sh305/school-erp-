// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("timetable-attendance-report")]
public sealed class ScreenTimetableAttendanceReportService(IMongoDatabase database)
    : ErpScreenService<ScreenTimetableAttendanceReportModel>(database, "timetable-attendance-report"), IScreenTimetableAttendanceReportService
{
}