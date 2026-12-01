// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the House master screen.</summary>
public sealed class ScreenHostelHouseMasterModel : ErpScreenModel
{
    [JsonPropertyName("houseName")]
    [Display(Name = "House name")]
    [StringLength(2000)]
    [Required]
    public string? HouseName { get; init; }

    [JsonPropertyName("hostelType")]
    [Display(Name = "Hostel type")]
    [StringLength(2000)]
    public string? HostelType { get; init; }

    [JsonPropertyName("warden")]
    [Display(Name = "Warden")]
    [StringLength(2000)]
    public string? Warden { get; init; }

    [JsonPropertyName("capacity")]
    [Display(Name = "Capacity")]
    public decimal? Capacity { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}