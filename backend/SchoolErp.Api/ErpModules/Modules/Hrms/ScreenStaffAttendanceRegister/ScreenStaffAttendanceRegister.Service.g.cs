// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("staff-attendance-register")]
public sealed class ScreenStaffAttendanceRegisterService(IMongoDatabase database)
    : ErpScreenService<ScreenStaffAttendanceRegisterModel>(database, "staff-attendance-register"), IScreenStaffAttendanceRegisterService
{
}