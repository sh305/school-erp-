// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("auxiliary-subjects")]
public sealed class ScreenAuxiliarySubjectsService(IMongoDatabase database)
    : ErpScreenService<ScreenAuxiliarySubjectsModel>(database, "auxiliary-subjects"), IScreenAuxiliarySubjectsService
{
}