// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("offers-enrollment")]
public sealed class ScreenOffersEnrollmentService(IMongoDatabase database)
    : ErpScreenService<ScreenOffersEnrollmentModel>(database, "offers-enrollment"), IScreenOffersEnrollmentService
{
}