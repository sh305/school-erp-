// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-notices")]
public sealed class ScreenHostelNoticesService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelNoticesModel>(database, "hostel-notices"), IScreenHostelNoticesService
{
}