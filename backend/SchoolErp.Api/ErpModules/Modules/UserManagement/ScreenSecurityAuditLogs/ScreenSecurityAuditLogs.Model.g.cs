// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Login History & Audit Logs screen.</summary>
public sealed class ScreenSecurityAuditLogsModel : ErpScreenModel
{
    [JsonPropertyName("timestamp")]
    [Display(Name = "Timestamp")]
    [StringLength(2000)]
    public string? Timestamp { get; init; }

    [JsonPropertyName("userName")]
    [Display(Name = "User")]
    [StringLength(2000)]
    public string? UserName { get; init; }

    [JsonPropertyName("eventType")]
    [Display(Name = "Action / event")]
    [StringLength(2000)]
    public string? EventType { get; init; }

    [JsonPropertyName("branchIp")]
    [Display(Name = "Branch / IP")]
    [StringLength(2000)]
    public string? BranchIp { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

    [JsonPropertyName("details")]
    [Display(Name = "Details")]
    [StringLength(2000)]
    public string? Details { get; init; }

}