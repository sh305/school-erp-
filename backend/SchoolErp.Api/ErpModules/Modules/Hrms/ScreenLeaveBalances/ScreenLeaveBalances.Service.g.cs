// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("leave-balances")]
public sealed class ScreenLeaveBalancesService(IMongoDatabase database)
    : ErpScreenService<ScreenLeaveBalancesModel>(database, "leave-balances"), IScreenLeaveBalancesService
{
}