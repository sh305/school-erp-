// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-room-transfer")]
public sealed class ScreenHostelRoomTransferService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelRoomTransferModel>(database, "hostel-room-transfer"), IScreenHostelRoomTransferService
{
}