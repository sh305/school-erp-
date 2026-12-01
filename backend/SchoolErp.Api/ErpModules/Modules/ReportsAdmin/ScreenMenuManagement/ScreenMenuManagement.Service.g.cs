// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("menu-management")]
public sealed class ScreenMenuManagementService(IMongoDatabase database)
    : ErpScreenService<ScreenMenuManagementModel>(database, "menu-management"), IScreenMenuManagementService
{
}