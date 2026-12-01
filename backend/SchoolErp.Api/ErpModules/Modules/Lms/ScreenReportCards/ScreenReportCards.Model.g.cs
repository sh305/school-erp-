// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Report cards screen.</summary>
public sealed class ScreenReportCardsModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("term")]
    [Display(Name = "Term")]
    [StringLength(2000)]
    public string? Term { get; init; }

    [JsonPropertyName("overallGrade")]
    [Display(Name = "Overall grade")]
    [StringLength(2000)]
    public string? OverallGrade { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}