// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("recruitment")]
public sealed class ScreenRecruitmentService(IMongoDatabase database)
    : ErpScreenService<ScreenRecruitmentModel>(database, "recruitment"), IScreenRecruitmentService
{
}