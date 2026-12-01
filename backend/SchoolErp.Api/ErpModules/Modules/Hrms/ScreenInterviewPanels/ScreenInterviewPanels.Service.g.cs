// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("interview-panels")]
public sealed class ScreenInterviewPanelsService(IMongoDatabase database)
    : ErpScreenService<ScreenInterviewPanelsModel>(database, "interview-panels"), IScreenInterviewPanelsService
{
}