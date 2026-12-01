// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Activity & audit log screen.</summary>
public sealed class ScreenAuditLogModel : ErpScreenModel
{
    [JsonPropertyName("activity")]
    [Display(Name = "Activity")]
    [StringLength(2000)]
    [Required]
    public string? Activity { get; init; }

    [JsonPropertyName("user")]
    [Display(Name = "User")]
    [StringLength(2000)]
    public string? User { get; init; }

    [JsonPropertyName("module")]
    [Display(Name = "Module")]
    [StringLength(2000)]
    public string? Module { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("details")]
    [Display(Name = "Details")]
    [StringLength(2000)]
    public string? Details { get; init; }

}