// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-amenities")]
public sealed class ScreenHostelAmenitiesService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelAmenitiesModel>(database, "hostel-amenities"), IScreenHostelAmenitiesService
{
}