// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-checkout")]
public sealed class ScreenHostelCheckoutService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelCheckoutModel>(database, "hostel-checkout"), IScreenHostelCheckoutService
{
}