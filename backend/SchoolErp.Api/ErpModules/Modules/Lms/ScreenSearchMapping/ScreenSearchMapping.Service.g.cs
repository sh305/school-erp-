// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("search-mapping")]
public sealed class ScreenSearchMappingService(IMongoDatabase database)
    : ErpScreenService<ScreenSearchMappingModel>(database, "search-mapping"), IScreenSearchMappingService
{
}