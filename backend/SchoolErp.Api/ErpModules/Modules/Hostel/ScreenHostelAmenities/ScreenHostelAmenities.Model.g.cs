// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Amenity master screen.</summary>
public sealed class ScreenHostelAmenitiesModel : ErpScreenModel
{
    [JsonPropertyName("amenityName")]
    [Display(Name = "Amenity name")]
    [StringLength(2000)]
    [Required]
    public string? AmenityName { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Description")]
    [StringLength(2000)]
    public string? Description { get; init; }

    [JsonPropertyName("charge")]
    [Display(Name = "Charge")]
    public decimal? Charge { get; init; }

    [JsonPropertyName("chargingFrequency")]
    [Display(Name = "Charging frequency")]
    [StringLength(2000)]
    public string? ChargingFrequency { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}