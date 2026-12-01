// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Working days & holidays screen.</summary>
public sealed class ScreenSetupWorkingDaysModel : ErpScreenModel
{
    [JsonPropertyName("applicableBranch")]
    [Display(Name = "Applicable branch")]
    [StringLength(2000)]
    public string? ApplicableBranch { get; init; }

    [JsonPropertyName("weeklyOffDays")]
    [Display(Name = "Weekly off days")]
    [StringLength(2000)]
    public string? WeeklyOffDays { get; init; }

    [JsonPropertyName("holidayName")]
    [Display(Name = "Holiday / event name")]
    [StringLength(2000)]
    public string? HolidayName { get; init; }

    [JsonPropertyName("holidayFrom")]
    [Display(Name = "From date")]
    public DateTimeOffset? HolidayFrom { get; init; }

    [JsonPropertyName("holidayTo")]
    [Display(Name = "To date")]
    public DateTimeOffset? HolidayTo { get; init; }

    [JsonPropertyName("holidayType")]
    [Display(Name = "Holiday type")]
    [StringLength(2000)]
    public string? HolidayType { get; init; }

}