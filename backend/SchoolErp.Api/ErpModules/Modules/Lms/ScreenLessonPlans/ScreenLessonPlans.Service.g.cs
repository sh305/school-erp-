// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("lesson-plans")]
public sealed class ScreenLessonPlansService(IMongoDatabase database)
    : ErpScreenService<ScreenLessonPlansModel>(database, "lesson-plans"), IScreenLessonPlansService
{
}