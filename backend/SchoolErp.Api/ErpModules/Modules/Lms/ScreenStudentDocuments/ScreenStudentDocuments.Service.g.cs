// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("student-documents")]
public sealed class ScreenStudentDocumentsService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentDocumentsModel>(database, "student-documents"), IScreenStudentDocumentsService
{
}