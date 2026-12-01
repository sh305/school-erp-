// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("dues-reminders")]
public sealed class ScreenDuesRemindersService(IMongoDatabase database)
    : ErpScreenService<ScreenDuesRemindersModel>(database, "dues-reminders"), IScreenDuesRemindersService
{
}