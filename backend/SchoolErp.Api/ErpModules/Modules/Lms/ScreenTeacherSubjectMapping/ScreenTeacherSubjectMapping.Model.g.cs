// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Teacher-subject mapping screen.</summary>
public sealed class ScreenTeacherSubjectMappingModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    [Required]
    public string? Subject { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    [Required]
    public string? Section { get; init; }

    [JsonPropertyName("periodsPerWeek")]
    [Display(Name = "Periods per week")]
    [Required]
    public decimal? PeriodsPerWeek { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    [Required]
    public string? AcademicYear { get; init; }

}