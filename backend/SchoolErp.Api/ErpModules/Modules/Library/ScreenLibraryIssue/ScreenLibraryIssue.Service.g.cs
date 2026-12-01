// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("library-issue")]
public sealed class ScreenLibraryIssueService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryIssueModel>(database, "library-issue"), IScreenLibraryIssueService
{
}