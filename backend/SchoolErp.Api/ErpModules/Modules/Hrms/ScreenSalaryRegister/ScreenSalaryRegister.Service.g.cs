// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("salary-register")]
public sealed class ScreenSalaryRegisterService(IMongoDatabase database)
    : ErpScreenService<ScreenSalaryRegisterModel>(database, "salary-register"), IScreenSalaryRegisterService
{
}