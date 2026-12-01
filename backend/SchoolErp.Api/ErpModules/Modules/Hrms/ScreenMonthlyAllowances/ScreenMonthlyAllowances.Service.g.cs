// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("monthly-allowances")]
public sealed class ScreenMonthlyAllowancesService(IMongoDatabase database)
    : ErpScreenService<ScreenMonthlyAllowancesModel>(database, "monthly-allowances"), IScreenMonthlyAllowancesService
{
}