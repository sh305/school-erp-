// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("notices")]
public sealed class ScreenNoticesService(IMongoDatabase database)
    : ErpScreenService<ScreenNoticesModel>(database, "notices"), IScreenNoticesService
{
}