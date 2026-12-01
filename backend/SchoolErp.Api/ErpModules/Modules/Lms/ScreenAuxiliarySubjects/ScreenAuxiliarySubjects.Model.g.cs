// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Auxiliary & activity subjects screen.</summary>
public sealed class ScreenAuxiliarySubjectsModel : ErpScreenModel
{
    [JsonPropertyName("subjectName")]
    [Display(Name = "Subject name")]
    [StringLength(2000)]
    [Required]
    public string? SubjectName { get; init; }

    [JsonPropertyName("subjectType")]
    [Display(Name = "Subject type")]
    [StringLength(2000)]
    public string? SubjectType { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}