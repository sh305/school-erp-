// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("security-audit-logs")]
public sealed class ScreenSecurityAuditLogsService(IMongoDatabase database)
    : ErpScreenService<ScreenSecurityAuditLogsModel>(database, "security-audit-logs"), IScreenSecurityAuditLogsService
{
}