// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("auto-timetable-generation")]
public sealed class ScreenAutoTimetableGenerationService(IMongoDatabase database)
    : ErpScreenService<ScreenAutoTimetableGenerationModel>(database, "auto-timetable-generation"), IScreenAutoTimetableGenerationService
{
}