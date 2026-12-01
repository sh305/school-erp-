// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Teacher lecture reports screen.</summary>
public sealed class ScreenTeacherLectureReportModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("lecturesAssigned")]
    [Display(Name = "Lectures assigned")]
    public decimal? LecturesAssigned { get; init; }

    [JsonPropertyName("lecturesCompleted")]
    [Display(Name = "Lectures completed")]
    public decimal? LecturesCompleted { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}