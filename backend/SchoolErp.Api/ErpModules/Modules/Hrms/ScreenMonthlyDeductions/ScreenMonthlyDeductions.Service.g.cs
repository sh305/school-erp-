// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("monthly-deductions")]
public sealed class ScreenMonthlyDeductionsService(IMongoDatabase database)
    : ErpScreenService<ScreenMonthlyDeductionsModel>(database, "monthly-deductions"), IScreenMonthlyDeductionsService
{
}