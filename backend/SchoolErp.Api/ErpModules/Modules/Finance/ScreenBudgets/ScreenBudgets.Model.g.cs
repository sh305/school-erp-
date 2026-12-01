// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Budgets screen.</summary>
public sealed class ScreenBudgetsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Budget name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("department")]
    [Display(Name = "Department")]
    [StringLength(2000)]
    public string? Department { get; init; }

    [JsonPropertyName("allocated")]
    [Display(Name = "Allocated")]
    public decimal? Allocated { get; init; }

    [JsonPropertyName("spent")]
    [Display(Name = "Spent")]
    public decimal? Spent { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}