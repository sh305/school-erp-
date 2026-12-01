// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("teacher-subject-mapping")]
public sealed class ScreenTeacherSubjectMappingService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherSubjectMappingModel>(database, "teacher-subject-mapping"), IScreenTeacherSubjectMappingService
{
}