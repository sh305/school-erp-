// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("timetable")]
public sealed class ScreenTimetableService(IMongoDatabase database)
    : ErpScreenService<ScreenTimetableModel>(database, "timetable"), IScreenTimetableService
{
}