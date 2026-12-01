// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Period extension & suspension screen.</summary>
public sealed class ScreenPeriodExtensionModel : ErpScreenModel
{
    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    [Required]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("reason")]
    [Display(Name = "Reason")]
    [StringLength(2000)]
    public string? Reason { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}