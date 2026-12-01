// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Library reports & summaries screen.</summary>
public sealed class ScreenLibraryReportsModel : ErpScreenModel
{
    [JsonPropertyName("reportName")]
    [Display(Name = "Report name")]
    [StringLength(2000)]
    [Required]
    public string? ReportName { get; init; }

    [JsonPropertyName("category")]
    [Display(Name = "Category")]
    [StringLength(2000)]
    public string? Category { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("generatedOn")]
    [Display(Name = "Generated on")]
    public DateTimeOffset? GeneratedOn { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}