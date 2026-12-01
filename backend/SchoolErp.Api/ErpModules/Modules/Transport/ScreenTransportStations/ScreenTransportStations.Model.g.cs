// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Stations & pickup points screen.</summary>
public sealed class ScreenTransportStationsModel : ErpScreenModel
{
    [JsonPropertyName("stationName")]
    [Display(Name = "Station name")]
    [StringLength(2000)]
    [Required]
    public string? StationName { get; init; }

    [JsonPropertyName("routeName")]
    [Display(Name = "Route name")]
    [StringLength(2000)]
    public string? RouteName { get; init; }

    [JsonPropertyName("address")]
    [Display(Name = "Address")]
    [StringLength(2000)]
    public string? Address { get; init; }

    [JsonPropertyName("pickupTime")]
    [Display(Name = "Pickup time")]
    [StringLength(2000)]
    public string? PickupTime { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}