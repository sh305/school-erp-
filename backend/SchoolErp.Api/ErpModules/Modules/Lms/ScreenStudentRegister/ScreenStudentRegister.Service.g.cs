// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("student-register")]
public sealed class ScreenStudentRegisterService(IMongoDatabase database)
    : ErpScreenService<ScreenStudentRegisterModel>(database, "student-register"), IScreenStudentRegisterService
{
}