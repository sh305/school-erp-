// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("school-settings")]
public sealed class ScreenSchoolSettingsService(IMongoDatabase database)
    : ErpScreenService<ScreenSchoolSettingsModel>(database, "school-settings"), IScreenSchoolSettingsService
{
}