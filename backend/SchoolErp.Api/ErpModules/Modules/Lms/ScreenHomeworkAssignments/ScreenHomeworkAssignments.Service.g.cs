// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("homework-assignments")]
public sealed class ScreenHomeworkAssignmentsService(IMongoDatabase database)
    : ErpScreenService<ScreenHomeworkAssignmentsModel>(database, "homework-assignments"), IScreenHomeworkAssignmentsService
{
}