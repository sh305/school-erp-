// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("holidays-shifts")]
public sealed class ScreenHolidaysShiftsService(IMongoDatabase database)
    : ErpScreenService<ScreenHolidaysShiftsModel>(database, "holidays-shifts"), IScreenHolidaysShiftsService
{
}