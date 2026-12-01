// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("user-accounts")]
public sealed class ScreenUserAccountsService(IMongoDatabase database)
    : ErpScreenService<ScreenUserAccountsModel>(database, "user-accounts"), IScreenUserAccountsService
{
}