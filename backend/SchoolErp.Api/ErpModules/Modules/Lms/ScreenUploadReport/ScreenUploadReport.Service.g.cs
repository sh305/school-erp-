// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using MongoDB.Driver;

[ErpScreen("upload-report")]
public sealed class ScreenUploadReportService(IMongoDatabase database)
    : ErpScreenService<ScreenUploadReportModel>(database, "upload-report"), IScreenUploadReportService
{
}