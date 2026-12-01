// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("role-menu-permissions")]
public sealed class ScreenRoleMenuPermissionsService(IMongoDatabase database)
    : ErpScreenService<ScreenRoleMenuPermissionsModel>(database, "role-menu-permissions"), IScreenRoleMenuPermissionsService
{
}