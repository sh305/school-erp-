// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the MCQ / subjective download screen.</summary>
public sealed class ScreenMcqDownloadModel : ErpScreenModel
{
    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    [Required]
    public string? Subject { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("questionType")]
    [Display(Name = "Question type")]
    [StringLength(2000)]
    public string? QuestionType { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

}