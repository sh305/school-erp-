// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("teacher-availability")]
public sealed class ScreenTeacherAvailabilityService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherAvailabilityModel>(database, "teacher-availability"), IScreenTeacherAvailabilityService
{
}