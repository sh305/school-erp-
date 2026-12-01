// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("setup-working-days")]
public sealed class ScreenSetupWorkingDaysService(IMongoDatabase database)
    : ErpScreenService<ScreenSetupWorkingDaysModel>(database, "setup-working-days"), IScreenSetupWorkingDaysService
{
}