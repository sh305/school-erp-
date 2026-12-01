// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("attendance-processing")]
public sealed class ScreenAttendanceProcessingService(IMongoDatabase database)
    : ErpScreenService<ScreenAttendanceProcessingModel>(database, "attendance-processing"), IScreenAttendanceProcessingService
{
}