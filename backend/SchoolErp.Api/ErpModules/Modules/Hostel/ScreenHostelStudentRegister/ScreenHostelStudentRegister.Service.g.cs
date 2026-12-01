// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-student-register")]
public sealed class ScreenHostelStudentRegisterService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelStudentRegisterModel>(database, "hostel-student-register"), IScreenHostelStudentRegisterService
{
}