// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Automatic timetable generation screen.</summary>
public sealed class ScreenAutoTimetableGenerationModel : ErpScreenModel
{
    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("periodsPerDay")]
    [Display(Name = "Periods per day")]
    public decimal? PeriodsPerDay { get; init; }

    [JsonPropertyName("schoolDays")]
    [Display(Name = "School days")]
    [StringLength(2000)]
    public string? SchoolDays { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}