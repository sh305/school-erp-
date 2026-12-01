// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-visitors")]
public sealed class ScreenHostelVisitorsService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelVisitorsModel>(database, "hostel-visitors"), IScreenHostelVisitorsService
{
}