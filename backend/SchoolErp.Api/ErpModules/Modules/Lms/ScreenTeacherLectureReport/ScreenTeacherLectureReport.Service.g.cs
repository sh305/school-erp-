// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("teacher-lecture-report")]
public sealed class ScreenTeacherLectureReportService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherLectureReportModel>(database, "teacher-lecture-report"), IScreenTeacherLectureReportService
{
}