// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("teacher-diary")]
public sealed class ScreenTeacherDiaryService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherDiaryModel>(database, "teacher-diary"), IScreenTeacherDiaryService
{
}