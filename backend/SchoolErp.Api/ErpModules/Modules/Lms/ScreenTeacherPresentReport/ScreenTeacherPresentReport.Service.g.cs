// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("teacher-present-report")]
public sealed class ScreenTeacherPresentReportService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherPresentReportModel>(database, "teacher-present-report"), IScreenTeacherPresentReportService
{
}