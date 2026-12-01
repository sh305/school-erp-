// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("student-subject-mapping")]
public sealed class ScreenStudentSubjectMappingService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentSubjectMappingModel>(database, "student-subject-mapping"), IScreenStudentSubjectMappingService
{
}