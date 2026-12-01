// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("attendance-regularization")]
public sealed class ScreenAttendanceRegularizationService(IMongoDatabase database)
    : ErpScreenService<ScreenAttendanceRegularizationModel>(database, "attendance-regularization"), IScreenAttendanceRegularizationService
{
}