// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("enquiry-inbox")]
public sealed class ScreenEnquiryInboxService(IMongoDatabase database)
    : ErpScreenService<ScreenEnquiryInboxModel>(database, "enquiry-inbox"), IScreenEnquiryInboxService
{
}