// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("subject-allocation")]
public sealed class ScreenSubjectAllocationService(IMongoDatabase database)
    : ErpScreenService<ScreenSubjectAllocationModel>(database, "subject-allocation"), IScreenSubjectAllocationService
{
}