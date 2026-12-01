// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("library-policies")]
public sealed class ScreenLibraryPoliciesService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryPoliciesModel>(database, "library-policies"), IScreenLibraryPoliciesService
{
}