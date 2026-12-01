// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("attendance-report")]
public sealed class ScreenAttendanceReportService(IMongoDatabase database)
    : ErpScreenService<ScreenAttendanceReportModel>(database, "attendance-report"), IScreenAttendanceReportService
{
}