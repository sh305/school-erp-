// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("scholarships")]
public sealed class ScreenScholarshipsService(IMongoDatabase database)
    : ErpScreenService<ScreenScholarshipsModel>(database, "scholarships"), IScreenScholarshipsService
{
}