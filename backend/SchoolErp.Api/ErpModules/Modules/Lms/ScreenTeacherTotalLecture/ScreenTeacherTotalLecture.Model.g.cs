// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Teacher total lectures screen.</summary>
public sealed class ScreenTeacherTotalLectureModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("lecturesAssigned")]
    [Display(Name = "Lectures assigned")]
    public decimal? LecturesAssigned { get; init; }

    [JsonPropertyName("lecturesCompleted")]
    [Display(Name = "Lectures completed")]
    public decimal? LecturesCompleted { get; init; }

}