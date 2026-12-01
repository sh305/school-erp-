// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("employee-loans")]
public sealed class ScreenEmployeeLoansService(IMongoDatabase database)
    : ErpScreenService<ScreenEmployeeLoansModel>(database, "employee-loans"), IScreenEmployeeLoansService
{
}