// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("salary-holds")]
public sealed class ScreenSalaryHoldsService(IMongoDatabase database)
    : ErpScreenService<ScreenSalaryHoldsModel>(database, "salary-holds"), IScreenSalaryHoldsService
{
}