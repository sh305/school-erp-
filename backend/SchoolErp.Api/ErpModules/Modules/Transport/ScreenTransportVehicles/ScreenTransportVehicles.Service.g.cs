// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("transport-vehicles")]
public sealed class ScreenTransportVehiclesService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportVehiclesModel>(database, "transport-vehicles"), IScreenTransportVehiclesService
{
}