// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("transport-stations")]
public sealed class ScreenTransportStationsService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportStationsModel>(database, "transport-stations"), IScreenTransportStationsService
{
}