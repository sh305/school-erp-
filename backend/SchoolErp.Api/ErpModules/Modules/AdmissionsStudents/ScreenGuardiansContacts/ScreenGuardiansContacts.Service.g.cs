// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("guardians-contacts")]
public sealed class ScreenGuardiansContactsService(IMongoDatabase database)
    : ErpScreenService<ScreenGuardiansContactsModel>(database, "guardians-contacts"), IScreenGuardiansContactsService
{
}