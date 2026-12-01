// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("library-reports")]
public sealed class ScreenLibraryReportsService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryReportsModel>(database, "library-reports"), IScreenLibraryReportsService
{
}