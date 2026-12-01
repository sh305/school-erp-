// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("section-allotment")]
public sealed class ScreenSectionAllotmentService(IMongoDatabase database)
    : ErpScreenService<ScreenSectionAllotmentModel>(database, "section-allotment"), IScreenSectionAllotmentService
{
}