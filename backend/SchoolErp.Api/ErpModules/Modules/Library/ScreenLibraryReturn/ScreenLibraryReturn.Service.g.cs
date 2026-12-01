// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("library-return")]
public sealed class ScreenLibraryReturnService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryReturnModel>(database, "library-return"), IScreenLibraryReturnService
{
}