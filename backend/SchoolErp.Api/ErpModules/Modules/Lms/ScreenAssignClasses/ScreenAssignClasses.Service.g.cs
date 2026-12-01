// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("assign-classes")]
public sealed class ScreenAssignClassesService(IMongoDatabase database)
    : ErpScreenService<ScreenAssignClassesModel>(database, "assign-classes"), IScreenAssignClassesService
{
}