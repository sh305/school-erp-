// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Section allotment screen.</summary>
public sealed class ScreenSectionAllotmentModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    [Required]
    public string? Section { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    public string? StudentId { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}