// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("transport-route-details")]
public sealed class ScreenTransportRouteDetailsService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportRouteDetailsModel>(database, "transport-route-details"), IScreenTransportRouteDetailsService
{
}