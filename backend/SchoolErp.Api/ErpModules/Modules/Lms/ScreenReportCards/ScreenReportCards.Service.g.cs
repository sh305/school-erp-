// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("report-cards")]
public sealed class ScreenReportCardsService(IMongoDatabase database)
    : ErpScreenService<ScreenReportCardsModel>(database, "report-cards"), IScreenReportCardsService
{
}