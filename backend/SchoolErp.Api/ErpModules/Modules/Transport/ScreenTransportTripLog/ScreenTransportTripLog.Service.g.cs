// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("transport-trip-log")]
public sealed class ScreenTransportTripLogService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportTripLogModel>(database, "transport-trip-log"), IScreenTransportTripLogService
{
}