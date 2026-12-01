// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-roll-call")]
public sealed class ScreenHostelRollCallService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelRollCallModel>(database, "hostel-roll-call"), IScreenHostelRollCallService
{
}