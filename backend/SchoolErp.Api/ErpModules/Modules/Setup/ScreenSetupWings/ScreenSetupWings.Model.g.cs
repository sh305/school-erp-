// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Wings / school levels screen.</summary>
public sealed class ScreenSetupWingsModel : ErpScreenModel
{
    [JsonPropertyName("branch")]
    [Display(Name = "Select branch")]
    [StringLength(2000)]
    public string? Branch { get; init; }

    [JsonPropertyName("wingName")]
    [Display(Name = "Wing name")]
    [StringLength(2000)]
    [Required]
    public string? WingName { get; init; }

    [JsonPropertyName("wingCode")]
    [Display(Name = "Wing short code")]
    [StringLength(2000)]
    [Required]
    public string? WingCode { get; init; }

    [JsonPropertyName("wingHead")]
    [Display(Name = "Wing head / coordinator")]
    [StringLength(2000)]
    public string? WingHead { get; init; }

    [JsonPropertyName("schoolTiming")]
    [Display(Name = "Default school timing")]
    [StringLength(2000)]
    public string? SchoolTiming { get; init; }

    [JsonPropertyName("wingStatus")]
    [Display(Name = "Wing active status")]
    public bool? WingStatus { get; init; }

}