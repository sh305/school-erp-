// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("employee-documents")]
public sealed class ScreenEmployeeDocumentsService(IMongoDatabase database)
    : ErpScreenService<ScreenEmployeeDocumentsModel>(database, "employee-documents"), IScreenEmployeeDocumentsService
{
}