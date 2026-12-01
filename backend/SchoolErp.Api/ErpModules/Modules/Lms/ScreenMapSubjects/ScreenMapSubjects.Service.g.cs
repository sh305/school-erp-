// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("map-subjects")]
public sealed class ScreenMapSubjectsService(IMongoDatabase database)
    : ErpScreenService<ScreenMapSubjectsModel>(database, "map-subjects"), IScreenMapSubjectsService
{
}