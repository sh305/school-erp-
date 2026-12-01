// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-house-master")]
public sealed class ScreenHostelHouseMasterService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelHouseMasterModel>(database, "hostel-house-master"), IScreenHostelHouseMasterService
{
}