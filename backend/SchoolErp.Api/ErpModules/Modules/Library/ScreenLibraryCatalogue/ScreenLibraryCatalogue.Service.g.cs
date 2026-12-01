// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("library-catalogue")]
public sealed class ScreenLibraryCatalogueService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryCatalogueModel>(database, "library-catalogue"), IScreenLibraryCatalogueService
{
}