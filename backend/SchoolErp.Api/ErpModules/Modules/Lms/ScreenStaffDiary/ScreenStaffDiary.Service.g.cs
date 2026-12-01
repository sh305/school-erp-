// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("staff-diary")]
public sealed class ScreenStaffDiaryService(IMongoDatabase database)
    : ErpScreenService<ScreenStaffDiaryModel>(database, "staff-diary"), IScreenStaffDiaryService
{
}