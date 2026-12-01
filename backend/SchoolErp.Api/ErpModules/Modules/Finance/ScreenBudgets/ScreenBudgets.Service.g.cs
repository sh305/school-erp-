// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("budgets")]
public sealed class ScreenBudgetsService(IMongoDatabase database)
    : ErpScreenService<ScreenBudgetsModel>(database, "budgets"), IScreenBudgetsService
{
}