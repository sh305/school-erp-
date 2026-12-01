// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("departments-designations")]
public sealed class ScreenDepartmentsDesignationsService(IMongoDatabase database)
    : ErpScreenService<ScreenDepartmentsDesignationsModel>(database, "departments-designations"), IScreenDepartmentsDesignationsService
{
}