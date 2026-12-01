// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("transport-time-zones")]
public sealed class ScreenTransportTimeZonesService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportTimeZonesModel>(database, "transport-time-zones"), IScreenTransportTimeZonesService
{
}