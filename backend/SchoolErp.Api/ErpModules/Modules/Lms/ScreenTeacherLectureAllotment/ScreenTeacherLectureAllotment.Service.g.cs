// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("teacher-lecture-allotment")]
public sealed class ScreenTeacherLectureAllotmentService(IMongoDatabase database)
    : ErpScreenService<ScreenTeacherLectureAllotmentModel>(database, "teacher-lecture-allotment"), IScreenTeacherLectureAllotmentService
{
}