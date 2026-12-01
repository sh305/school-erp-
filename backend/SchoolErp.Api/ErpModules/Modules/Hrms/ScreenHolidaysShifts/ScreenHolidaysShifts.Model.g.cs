// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Staff holidays & shifts screen.</summary>
public sealed class ScreenHolidaysShiftsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Holiday / shift name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("startTime")]
    [Display(Name = "Shift start")]
    [StringLength(2000)]
    public string? StartTime { get; init; }

    [JsonPropertyName("endTime")]
    [Display(Name = "Shift end")]
    [StringLength(2000)]
    public string? EndTime { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}