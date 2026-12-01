// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("attendance-details")]
public sealed class ScreenAttendanceDetailsService(IMongoDatabase database)
    : ErpScreenService<ScreenAttendanceDetailsModel>(database, "attendance-details"), IScreenAttendanceDetailsService
{
}