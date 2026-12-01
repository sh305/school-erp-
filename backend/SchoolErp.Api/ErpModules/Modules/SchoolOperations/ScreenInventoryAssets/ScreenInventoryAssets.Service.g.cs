// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("inventory-assets")]
public sealed class ScreenInventoryAssetsService(IMongoDatabase database)
    : ErpScreenService<ScreenInventoryAssetsModel>(database, "inventory-assets"), IScreenInventoryAssetsService
{
}