// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("teacher-total-lecture")]
public sealed class ScreenTeacherTotalLectureService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherTotalLectureModel>(database, "teacher-total-lecture"), IScreenTeacherTotalLectureService
{
}