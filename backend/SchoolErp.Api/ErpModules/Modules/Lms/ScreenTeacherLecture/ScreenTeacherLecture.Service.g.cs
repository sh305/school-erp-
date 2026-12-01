// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("teacher-lecture")]
public sealed class ScreenTeacherLectureService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherLectureModel>(database, "teacher-lecture"), IScreenTeacherLectureService
{
}