// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("examinations")]
public sealed class ScreenExaminationsService(IMongoDatabase database)
    : ErpScreenService<ScreenExaminationsModel>(database, "examinations"), IScreenExaminationsService
{
}