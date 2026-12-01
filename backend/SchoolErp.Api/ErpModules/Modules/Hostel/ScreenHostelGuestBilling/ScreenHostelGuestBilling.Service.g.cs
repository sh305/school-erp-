// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hostel-guest-billing")]
public sealed class ScreenHostelGuestBillingService(IMongoDatabase database)
    : ErpScreenService<ScreenHostelGuestBillingModel>(database, "hostel-guest-billing"), IScreenHostelGuestBillingService
{
}