// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Route & stop sequence screen.</summary>
public sealed class ScreenTransportRouteDetailsModel : ErpScreenModel
{
    [JsonPropertyName("routeName")]
    [Display(Name = "Route name")]
    [StringLength(2000)]
    [Required]
    public string? RouteName { get; init; }

    [JsonPropertyName("stopName")]
    [Display(Name = "Stop name")]
    [StringLength(2000)]
    [Required]
    public string? StopName { get; init; }

    [JsonPropertyName("stopOrder")]
    [Display(Name = "Stop order")]
    public decimal? StopOrder { get; init; }

    [JsonPropertyName("arrivalTime")]
    [Display(Name = "Arrival time")]
    [StringLength(2000)]
    public string? ArrivalTime { get; init; }

    [JsonPropertyName("distanceKm")]
    [Display(Name = "Distance (km)")]
    public decimal? DistanceKm { get; init; }

}