// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("mcq-download")]
public sealed class ScreenMcqDownloadService(IMongoDatabase database)
    : ErpScreenService<ScreenMcqDownloadModel>(database, "mcq-download"), IScreenMcqDownloadService
{
}