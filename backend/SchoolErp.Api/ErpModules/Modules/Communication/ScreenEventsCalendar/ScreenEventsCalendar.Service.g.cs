// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("events-calendar")]
public sealed class ScreenEventsCalendarService(IMongoDatabase database)
    : ErpScreenService<ScreenEventsCalendarModel>(database, "events-calendar"), IScreenEventsCalendarService
{
}