// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Exam schedules screen.</summary>
public sealed class ScreenExaminationsModel : ErpScreenModel
{
    [JsonPropertyName("examName")]
    [Display(Name = "Exam name")]
    [StringLength(2000)]
    [Required]
    public string? ExamName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("startDate")]
    [Display(Name = "Start date")]
    public DateTimeOffset? StartDate { get; init; }

    [JsonPropertyName("endDate")]
    [Display(Name = "End date")]
    public DateTimeOffset? EndDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}