// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("user-permission-overrides")]
public sealed class ScreenUserPermissionOverridesService(IMongoDatabase database)
    : ErpScreenService<ScreenUserPermissionOverridesModel>(database, "user-permission-overrides"), IScreenUserPermissionOverridesService
{
}