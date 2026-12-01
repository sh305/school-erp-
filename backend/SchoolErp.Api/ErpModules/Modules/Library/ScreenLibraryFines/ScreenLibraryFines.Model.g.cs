// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Fine types & overdue fines screen.</summary>
public sealed class ScreenLibraryFinesModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Fine type")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Fine amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("dailyRate")]
    [Display(Name = "Daily overdue rate")]
    public decimal? DailyRate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}