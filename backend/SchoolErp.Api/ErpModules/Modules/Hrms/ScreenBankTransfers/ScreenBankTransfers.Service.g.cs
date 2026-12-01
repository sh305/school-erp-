// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("bank-transfers")]
public sealed class ScreenBankTransfersService(IMongoDatabase database)
    : ErpScreenService<ScreenBankTransfersModel>(database, "bank-transfers"), IScreenBankTransfersService
{
}