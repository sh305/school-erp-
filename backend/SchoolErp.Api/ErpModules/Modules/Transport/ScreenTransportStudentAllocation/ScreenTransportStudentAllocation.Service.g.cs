// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("transport-student-allocation")]
public sealed class ScreenTransportStudentAllocationService(IMongoDatabase database)
    : ErpScreenService<ScreenTransportStudentAllocationModel>(database, "transport-student-allocation"), IScreenTransportStudentAllocationService
{
}