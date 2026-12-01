// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Teacher periods screen.</summary>
public sealed class ScreenTeacherPeriodsModel : ErpScreenModel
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

    [JsonPropertyName("periodsAssigned")]
    [Display(Name = "Periods assigned")]
    public decimal? PeriodsAssigned { get; init; }

    [JsonPropertyName("periodsCompleted")]
    [Display(Name = "Periods completed")]
    public decimal? PeriodsCompleted { get; init; }

}