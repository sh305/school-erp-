// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("allowances-deductions")]
public sealed class ScreenAllowancesDeductionsService(IMongoDatabase database)
    : ErpScreenService<ScreenAllowancesDeductionsModel>(database, "allowances-deductions"), IScreenAllowancesDeductionsService
{
}