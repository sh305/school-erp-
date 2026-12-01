// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Attendance geofence (Map) screen.</summary>
public sealed class ScreenHrmsGeofenceModel : ErpScreenModel
{
    [JsonPropertyName("branchCode")]
    [Display(Name = "Branch / school")]
    [StringLength(2000)]
    public string? BranchCode { get; init; }

    [JsonPropertyName("latitude")]
    [Display(Name = "Latitude")]
    [Required]
    public decimal? Latitude { get; init; }

    [JsonPropertyName("longitude")]
    [Display(Name = "Longitude")]
    [Required]
    public decimal? Longitude { get; init; }

    [JsonPropertyName("radiusMeters")]
    [Display(Name = "Radius (metres)")]
    [Required]
    public decimal? RadiusMeters { get; init; }

}