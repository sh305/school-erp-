// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("audit-log")]
public sealed class ScreenAuditLogService(IMongoDatabase database)
    : ErpScreenService<ScreenAuditLogModel>(database, "audit-log"), IScreenAuditLogService
{
}