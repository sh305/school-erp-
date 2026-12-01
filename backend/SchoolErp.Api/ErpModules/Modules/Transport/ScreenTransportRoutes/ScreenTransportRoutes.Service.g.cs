// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("transport-routes")]
public sealed class ScreenTransportRoutesService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportRoutesModel>(database, "transport-routes"), IScreenTransportRoutesService
{
}