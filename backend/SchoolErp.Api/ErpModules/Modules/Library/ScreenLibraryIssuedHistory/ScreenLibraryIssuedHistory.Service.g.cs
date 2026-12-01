// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("library-issued-history")]
public sealed class ScreenLibraryIssuedHistoryService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryIssuedHistoryModel>(database, "library-issued-history"), IScreenLibraryIssuedHistoryService
{
}