// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Daily trip log screen.</summary>
public sealed class ScreenTransportTripLogModel : ErpScreenModel
{
    [JsonPropertyName("tripDate")]
    [Display(Name = "Trip date")]
    [Required]
    public DateTimeOffset? TripDate { get; init; }

    [JsonPropertyName("routeName")]
    [Display(Name = "Route name")]
    [StringLength(2000)]
    [Required]
    public string? RouteName { get; init; }

    [JsonPropertyName("vehicleNumber")]
    [Display(Name = "Vehicle number")]
    [StringLength(2000)]
    public string? VehicleNumber { get; init; }

    [JsonPropertyName("driver")]
    [Display(Name = "Driver")]
    [StringLength(2000)]
    public string? Driver { get; init; }

    [JsonPropertyName("departureTime")]
    [Display(Name = "Departure time")]
    [StringLength(2000)]
    public string? DepartureTime { get; init; }

    [JsonPropertyName("arrivalTime")]
    [Display(Name = "Arrival time")]
    [StringLength(2000)]
    public string? ArrivalTime { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}