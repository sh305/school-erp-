// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("library-barcodes")]
public sealed class ScreenLibraryBarcodesService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryBarcodesModel>(database, "library-barcodes"), IScreenLibraryBarcodesService
{
}