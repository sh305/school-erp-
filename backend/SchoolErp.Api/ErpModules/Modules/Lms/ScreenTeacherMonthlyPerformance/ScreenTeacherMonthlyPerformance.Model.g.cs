// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Teacher monthly performance screen.</summary>
public sealed class ScreenTeacherMonthlyPerformanceModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Month")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("attendancePercentage")]
    [Display(Name = "Attendance percentage")]
    public decimal? AttendancePercentage { get; init; }

    [JsonPropertyName("lecturesCompleted")]
    [Display(Name = "Lectures completed")]
    public decimal? LecturesCompleted { get; init; }

}