// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("study-materials")]
public sealed class ScreenStudyMaterialsService(IMongoDatabase database)
    : ErpScreenService<ScreenStudyMaterialsModel>(database, "study-materials"), IScreenStudyMaterialsService
{
}