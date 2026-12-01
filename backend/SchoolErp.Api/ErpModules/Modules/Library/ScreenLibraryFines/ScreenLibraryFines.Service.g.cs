// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("library-fines")]
public sealed class ScreenLibraryFinesService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryFinesModel>(database, "library-fines"), IScreenLibraryFinesService
{
}