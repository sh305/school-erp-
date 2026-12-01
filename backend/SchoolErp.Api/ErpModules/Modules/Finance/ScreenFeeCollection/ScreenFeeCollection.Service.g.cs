// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("fee-collection")]
public sealed class ScreenFeeCollectionService(IMongoDatabase database)
    : ErpScreenService<ScreenFeeCollectionModel>(database, "fee-collection"), IScreenFeeCollectionService
{
}