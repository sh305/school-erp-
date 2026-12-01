// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hrms-attendance-history")]
public sealed class ScreenHrmsAttendanceHistoryService(IMongoDatabase database)
    : ErpScreenService<ScreenHrmsAttendanceHistoryModel>(database, "hrms-attendance-history"), IScreenHrmsAttendanceHistoryService
{
}