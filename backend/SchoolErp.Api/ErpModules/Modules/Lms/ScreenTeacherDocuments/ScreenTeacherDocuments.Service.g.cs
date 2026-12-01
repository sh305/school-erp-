// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("teacher-documents")]
public sealed class ScreenTeacherDocumentsService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherDocumentsModel>(database, "teacher-documents"), IScreenTeacherDocumentsService
{
}