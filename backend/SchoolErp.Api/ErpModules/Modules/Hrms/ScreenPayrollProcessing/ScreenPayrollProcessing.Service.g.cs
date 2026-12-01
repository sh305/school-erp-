// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("payroll-processing")]
public sealed class ScreenPayrollProcessingService(IMongoDatabase database)
    : ErpScreenService<ScreenPayrollProcessingModel>(database, "payroll-processing"), IScreenPayrollProcessingService
{
}