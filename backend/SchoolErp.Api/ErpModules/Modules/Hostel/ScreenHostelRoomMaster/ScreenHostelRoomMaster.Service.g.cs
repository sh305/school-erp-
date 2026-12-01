// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-room-master")]
public sealed class ScreenHostelRoomMasterService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelRoomMasterModel>(database, "hostel-room-master"), IScreenHostelRoomMasterService
{
}