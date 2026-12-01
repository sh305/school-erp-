// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Facilities & maintenance screen.</summary>
public sealed class ScreenFacilitiesMaintenanceModel : ErpScreenModel
{
    [JsonPropertyName("request")]
    [Display(Name = "Request / issue")]
    [StringLength(2000)]
    [Required]
    public string? Request { get; init; }

    [JsonPropertyName("location")]
    [Display(Name = "Location")]
    [StringLength(2000)]
    public string? Location { get; init; }

    [JsonPropertyName("reportedBy")]
    [Display(Name = "Reported by")]
    [StringLength(2000)]
    public string? ReportedBy { get; init; }

    [JsonPropertyName("reportedOn")]
    [Display(Name = "Reported on")]
    public DateTimeOffset? ReportedOn { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}