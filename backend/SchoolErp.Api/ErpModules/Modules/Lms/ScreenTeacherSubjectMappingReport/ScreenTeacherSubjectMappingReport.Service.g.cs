// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("teacher-subject-mapping-report")]
public sealed class ScreenTeacherSubjectMappingReportService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherSubjectMappingReportModel>(database, "teacher-subject-mapping-report"), IScreenTeacherSubjectMappingReportService
{
}