// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-room-inventory")]
public sealed class ScreenHostelRoomInventoryService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelRoomInventoryModel>(database, "hostel-room-inventory"), IScreenHostelRoomInventoryService
{
}