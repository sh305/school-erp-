// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("transport-change-requests")]
public sealed class ScreenTransportChangeRequestsService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportChangeRequestsModel>(database, "transport-change-requests"), IScreenTransportChangeRequestsService
{
}