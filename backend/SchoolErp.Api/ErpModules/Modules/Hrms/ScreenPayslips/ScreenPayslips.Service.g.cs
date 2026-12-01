// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("payslips")]
public sealed class ScreenPayslipsService(IMongoDatabase database)
    : ErpScreenService<ScreenPayslipsModel>(database, "payslips"), IScreenPayslipsService
{
}