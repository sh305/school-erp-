// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Holidays & school calendar screen.</summary>
public sealed class ScreenSetupWorkingDaysModel : ErpScreenModel
{
    [JsonPropertyName("holidayName")]
    [Display(Name = "Holiday / event name")]
    [StringLength(2000)]
    [Required]
    public string? HolidayName { get; init; }

    [JsonPropertyName("applicableBranch")]
    [Display(Name = "Branch / campus")]
    [StringLength(2000)]
    public string? ApplicableBranch { get; init; }

    [JsonPropertyName("holidayFrom")]
    [Display(Name = "From date")]
    [Required]
    public DateTimeOffset? HolidayFrom { get; init; }

    [JsonPropertyName("holidayTo")]
    [Display(Name = "To date")]
    public DateTimeOffset? HolidayTo { get; init; }

    [JsonPropertyName("holidayType")]
    [Display(Name = "Holiday type")]
    [StringLength(2000)]
    public string? HolidayType { get; init; }

}