// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("facilities-maintenance")]
public sealed class ScreenFacilitiesMaintenanceService(IMongoDatabase database)
    : ErpScreenService<ScreenFacilitiesMaintenanceModel>(database, "facilities-maintenance"), IScreenFacilitiesMaintenanceService
{
}