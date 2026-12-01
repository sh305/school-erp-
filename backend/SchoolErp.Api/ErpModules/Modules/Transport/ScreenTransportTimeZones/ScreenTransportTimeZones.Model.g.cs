// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Transport time settings screen.</summary>
public sealed class ScreenTransportTimeZonesModel : ErpScreenModel
{
    [JsonPropertyName("zoneName")]
    [Display(Name = "Time zone name")]
    [StringLength(2000)]
    [Required]
    public string? ZoneName { get; init; }

    [JsonPropertyName("routeName")]
    [Display(Name = "Route name")]
    [StringLength(2000)]
    public string? RouteName { get; init; }

    [JsonPropertyName("startTime")]
    [Display(Name = "Start time")]
    [StringLength(2000)]
    public string? StartTime { get; init; }

    [JsonPropertyName("endTime")]
    [Display(Name = "End time")]
    [StringLength(2000)]
    public string? EndTime { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}