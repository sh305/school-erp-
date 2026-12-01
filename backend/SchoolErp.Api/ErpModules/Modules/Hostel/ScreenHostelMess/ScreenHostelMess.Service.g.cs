// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-mess")]
public sealed class ScreenHostelMessService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelMessModel>(database, "hostel-mess"), IScreenHostelMessService
{
}