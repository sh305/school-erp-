// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("expenses")]
public sealed class ScreenExpensesService(IMongoDatabase database)
    : ErpScreenService<ScreenExpensesModel>(database, "expenses"), IScreenExpensesService
{
}