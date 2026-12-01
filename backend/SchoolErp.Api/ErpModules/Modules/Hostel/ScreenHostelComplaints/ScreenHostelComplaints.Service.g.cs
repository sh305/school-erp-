// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-complaints")]
public sealed class ScreenHostelComplaintsService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelComplaintsModel>(database, "hostel-complaints"), IScreenHostelComplaintsService
{
}