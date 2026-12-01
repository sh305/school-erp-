// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("setup-branch-access")]
public sealed class ScreenSetupBranchAccessService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupBranchAccessModel>(database, "setup-branch-access"), IScreenSetupBranchAccessService
{
}