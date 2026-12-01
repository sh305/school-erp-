// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("library-ebooks")]
public sealed class ScreenLibraryEbooksService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryEbooksModel>(database, "library-ebooks"), IScreenLibraryEbooksService
{
}