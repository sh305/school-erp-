// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("hrms-verify-teachers")]
public sealed class ScreenHrmsVerifyTeachersService(IMongoDatabase database)
    : ErpScreenService<ScreenHrmsVerifyTeachersModel>(database, "hrms-verify-teachers"), IScreenHrmsVerifyTeachersService
{
}