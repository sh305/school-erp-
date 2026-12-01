// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-leave-requests")]
public sealed class ScreenHostelLeaveRequestsService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelLeaveRequestsModel>(database, "hostel-leave-requests"), IScreenHostelLeaveRequestsService
{
}