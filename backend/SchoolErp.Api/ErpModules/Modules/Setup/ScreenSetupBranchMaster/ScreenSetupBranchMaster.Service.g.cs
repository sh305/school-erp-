// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("setup-branch-master")]
public sealed class ScreenSetupBranchMasterService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupBranchMasterModel>(database, "setup-branch-master"), IScreenSetupBranchMasterService
{
}