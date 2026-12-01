// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("library-vendors")]
public sealed class ScreenLibraryVendorsService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryVendorsModel>(database, "library-vendors"), IScreenLibraryVendorsService
{
}