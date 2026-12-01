// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("staff-attendance")]
public sealed class ScreenStaffAttendanceService(IMongoDatabase database)
    : ErpScreenService<ScreenStaffAttendanceModel>(database, "staff-attendance"), IScreenStaffAttendanceService
{
}