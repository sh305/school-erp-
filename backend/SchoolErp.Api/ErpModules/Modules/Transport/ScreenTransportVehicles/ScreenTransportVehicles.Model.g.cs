// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Vehicles & drivers screen.</summary>
public sealed class ScreenTransportVehiclesModel : ErpScreenModel
{
    [JsonPropertyName("vehicleNumber")]
    [Display(Name = "Bus / vehicle no.")]
    [StringLength(2000)]
    [Required]
    public string? VehicleNumber { get; init; }

    [JsonPropertyName("vehicleType")]
    [Display(Name = "Vehicle type")]
    [StringLength(2000)]
    public string? VehicleType { get; init; }

    [JsonPropertyName("driver")]
    [Display(Name = "Driver name")]
    [StringLength(2000)]
    public string? Driver { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Driver phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("capacity")]
    [Display(Name = "Seat capacity")]
    public decimal? Capacity { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}