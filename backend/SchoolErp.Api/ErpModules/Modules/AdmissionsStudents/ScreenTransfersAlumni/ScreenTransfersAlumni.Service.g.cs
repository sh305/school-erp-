// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("transfers-alumni")]
public sealed class ScreenTransfersAlumniService(IMongoDatabase database)
    : ErpScreenService<ScreenTransfersAlumniModel>(database, "transfers-alumni"), IScreenTransfersAlumniService
{
}