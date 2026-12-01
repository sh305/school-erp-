// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-bulk-allotment")]
public sealed class ScreenHostelBulkAllotmentService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelBulkAllotmentModel>(database, "hostel-bulk-allotment"), IScreenHostelBulkAllotmentService
{
}