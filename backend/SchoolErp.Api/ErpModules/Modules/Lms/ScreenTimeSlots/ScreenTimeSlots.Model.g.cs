// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Time slots & breaks screen.</summary>
public sealed class ScreenTimeSlotsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Period / break name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("startTime")]
    [Display(Name = "Start time")]
    [StringLength(2000)]
    public string? StartTime { get; init; }

    [JsonPropertyName("endTime")]
    [Display(Name = "End time")]
    [StringLength(2000)]
    public string? EndTime { get; init; }

    [JsonPropertyName("periodOrder")]
    [Display(Name = "Order")]
    public decimal? PeriodOrder { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}