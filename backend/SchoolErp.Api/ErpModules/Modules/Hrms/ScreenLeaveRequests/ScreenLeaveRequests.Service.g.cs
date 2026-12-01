// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("leave-requests")]
public sealed class ScreenLeaveRequestsService(IMongoDatabase database)
    : ErpScreenService<ScreenLeaveRequestsModel>(database, "leave-requests"), IScreenLeaveRequestsService
{
}