// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("roles-permissions")]
public sealed class ScreenRolesPermissionsService(IMongoDatabase database)
    : ErpScreenService<ScreenRolesPermissionsModel>(database, "roles-permissions"), IScreenRolesPermissionsService
{
}