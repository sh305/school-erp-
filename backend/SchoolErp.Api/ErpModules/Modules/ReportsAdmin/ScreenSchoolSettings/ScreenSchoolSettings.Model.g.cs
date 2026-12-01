// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the School profile & settings screen.</summary>
public sealed class ScreenSchoolSettingsModel : ErpScreenModel
{
    [JsonPropertyName("schoolName")]
    [Display(Name = "School name")]
    [StringLength(2000)]
    [Required]
    public string? SchoolName { get; init; }

    [JsonPropertyName("address")]
    [Display(Name = "Address")]
    [StringLength(2000)]
    public string? Address { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

    [JsonPropertyName("website")]
    [Display(Name = "Website")]
    [StringLength(2000)]
    public string? Website { get; init; }

}