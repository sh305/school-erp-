// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("time-slots")]
public sealed class ScreenTimeSlotsService(IMongoDatabase database)
    : ErpScreenService<ScreenTimeSlotsModel>(database, "time-slots"), IScreenTimeSlotsService
{
}