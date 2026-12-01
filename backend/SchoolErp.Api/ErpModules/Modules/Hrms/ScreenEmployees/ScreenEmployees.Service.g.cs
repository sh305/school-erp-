// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("employees")]
public sealed class ScreenEmployeesService(IMongoDatabase database)
    : ErpScreenService<ScreenEmployeesModel>(database, "employees"), IScreenEmployeesService
{
}