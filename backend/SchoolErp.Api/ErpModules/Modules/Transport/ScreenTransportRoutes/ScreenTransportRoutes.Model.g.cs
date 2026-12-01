// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Routes & stops screen.</summary>
public sealed class ScreenTransportRoutesModel : ErpScreenModel
{
    [JsonPropertyName("routeName")]
    [Display(Name = "Route name")]
    [StringLength(2000)]
    [Required]
    public string? RouteName { get; init; }

    [JsonPropertyName("vehicle")]
    [Display(Name = "Assigned vehicle")]
    [StringLength(2000)]
    public string? Vehicle { get; init; }

    [JsonPropertyName("driver")]
    [Display(Name = "Driver")]
    [StringLength(2000)]
    public string? Driver { get; init; }

    [JsonPropertyName("stops")]
    [Display(Name = "Stops list")]
    [StringLength(2000)]
    public string? Stops { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}