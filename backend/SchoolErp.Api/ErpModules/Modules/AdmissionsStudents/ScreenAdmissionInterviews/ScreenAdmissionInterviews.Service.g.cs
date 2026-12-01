// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("admission-interviews")]
public sealed class ScreenAdmissionInterviewsService(IMongoDatabase database)
    : ErpScreenService<ScreenAdmissionInterviewsModel>(database, "admission-interviews"), IScreenAdmissionInterviewsService
{
}