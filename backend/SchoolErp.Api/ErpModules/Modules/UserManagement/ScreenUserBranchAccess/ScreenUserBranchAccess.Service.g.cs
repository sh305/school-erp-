// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("user-branch-access")]
public sealed class ScreenUserBranchAccessService(IMongoDatabase database)
    : ErpScreenService<ScreenUserBranchAccessModel>(database, "user-branch-access"), IScreenUserBranchAccessService
{
}