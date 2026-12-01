// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("parent-messages")]
public sealed class ScreenParentMessagesService(IMongoDatabase database)
    : ErpScreenService<ScreenParentMessagesModel>(database, "parent-messages"), IScreenParentMessagesService
{
}