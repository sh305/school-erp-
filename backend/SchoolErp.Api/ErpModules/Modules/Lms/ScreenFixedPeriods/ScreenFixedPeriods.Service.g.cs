// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("fixed-periods")]
public sealed class ScreenFixedPeriodsService(IMongoDatabase database)
    : ErpScreenService<ScreenFixedPeriodsModel>(database, "fixed-periods"), IScreenFixedPeriodsService
{
}