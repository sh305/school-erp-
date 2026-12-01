// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-allotment")]
public sealed class ScreenHostelAllotmentService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelAllotmentModel>(database, "hostel-allotment"), IScreenHostelAllotmentService
{
}