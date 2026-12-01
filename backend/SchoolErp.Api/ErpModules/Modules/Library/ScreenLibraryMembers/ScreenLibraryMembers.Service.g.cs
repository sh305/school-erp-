// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("library-members")]
public sealed class ScreenLibraryMembersService(IMongoDatabase database)
    : ErpScreenService<ScreenLibraryMembersModel>(database, "library-members"), IScreenLibraryMembersService
{
}