// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-prebooking")]
public sealed class ScreenHostelPrebookingService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelPrebookingModel>(database, "hostel-prebooking"), IScreenHostelPrebookingService
{
}