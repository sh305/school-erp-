// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("library-categories")]
public sealed class ScreenLibraryCategoriesService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryCategoriesModel>(database, "library-categories"), IScreenLibraryCategoriesService
{
}