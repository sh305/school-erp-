// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("fee-structures")]
public sealed class ScreenFeeStructuresService(IMongoDatabase database)
    : ErpScreenService<ScreenFeeStructuresModel>(database, "fee-structures"), IScreenFeeStructuresService
{
}