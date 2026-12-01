// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Hostels & wardens screen.</summary>
public sealed class ScreenHostelHouseMasterModel : ErpScreenModel
{
    [JsonPropertyName("houseName")]
    [Display(Name = "Hostel / house name")]
    [StringLength(2000)]
    [Required]
    public string? HouseName { get; init; }

    [JsonPropertyName("hostelType")]
    [Display(Name = "Hostel type")]
    [StringLength(2000)]
    public string? HostelType { get; init; }

    [JsonPropertyName("warden")]
    [Display(Name = "Warden name")]
    [StringLength(2000)]
    public string? Warden { get; init; }

    [JsonPropertyName("capacity")]
    [Display(Name = "Total beds")]
    public decimal? Capacity { get; init; }

    [JsonPropertyName("branch")]
    [Display(Name = "Branch / campus")]
    [StringLength(2000)]
    public string? Branch { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}