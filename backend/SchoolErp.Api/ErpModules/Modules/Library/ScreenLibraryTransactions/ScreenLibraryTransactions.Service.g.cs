// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("library-transactions")]
public sealed class ScreenLibraryTransactionsService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryTransactionsModel>(database, "library-transactions"), IScreenLibraryTransactionsService
{
}