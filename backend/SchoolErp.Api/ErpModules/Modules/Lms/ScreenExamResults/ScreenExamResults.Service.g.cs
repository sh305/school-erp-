// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("exam-results")]
public sealed class ScreenExamResultsService(IMongoDatabase database)
    : ErpScreenService<ScreenExamResultsModel>(database, "exam-results"), IScreenExamResultsService
{
}