// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("manual-timetable")]
public sealed class ScreenManualTimetableService(IMongoDatabase database)
    : ErpScreenService<ScreenManualTimetableModel>(database, "manual-timetable"), IScreenManualTimetableService
{
}