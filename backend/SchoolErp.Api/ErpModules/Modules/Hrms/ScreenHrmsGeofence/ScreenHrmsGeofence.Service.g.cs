// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hrms-geofence")]
public sealed class ScreenHrmsGeofenceService(IMongoDatabase database)
    : ErpScreenService<ScreenHrmsGeofenceModel>(database, "hrms-geofence"), IScreenHrmsGeofenceService
{
}