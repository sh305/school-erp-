// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("question-bank")]
public sealed class ScreenQuestionBankService(IMongoDatabase database)
    : ErpScreenService<ScreenQuestionBankModel>(database, "question-bank"), IScreenQuestionBankService
{
}