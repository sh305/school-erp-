// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("student-directory")]
public sealed class ScreenStudentDirectoryService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentDirectoryModel>(database, "student-directory"), IScreenStudentDirectoryService
{
}