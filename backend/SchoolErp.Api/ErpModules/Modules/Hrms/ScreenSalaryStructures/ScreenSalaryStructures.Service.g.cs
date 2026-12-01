// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("salary-structures")]
public sealed class ScreenSalaryStructuresService(IMongoDatabase database)
    : ErpScreenService<ScreenSalaryStructuresModel>(database, "salary-structures"), IScreenSalaryStructuresService
{
}