// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("academic-years")]
public sealed class ScreenAcademicYearsService(IMongoDatabase database)
    : ErpScreenService<ScreenAcademicYearsModel>(database, "academic-years"), IScreenAcademicYearsService
{
}