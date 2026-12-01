// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("setup-organization-profile")]
public sealed class ScreenSetupOrganizationProfileService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupOrganizationProfileModel>(database, "setup-organization-profile"), IScreenSetupOrganizationProfileService
{
}