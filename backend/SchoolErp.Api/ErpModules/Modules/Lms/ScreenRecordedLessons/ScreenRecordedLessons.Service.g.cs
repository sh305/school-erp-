// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("recorded-lessons")]
public sealed class ScreenRecordedLessonsService(IMongoDatabase database)
    : ErpScreenService<ScreenRecordedLessonsModel>(database, "recorded-lessons"), IScreenRecordedLessonsService
{
}