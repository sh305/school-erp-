// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Question bank & quizzes screen.</summary>
public sealed class ScreenQuestionBankModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Topic / question")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    [Required]
    public string? Subject { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("questionType")]
    [Display(Name = "Question type")]
    [StringLength(2000)]
    public string? QuestionType { get; init; }

    [JsonPropertyName("difficulty")]
    [Display(Name = "Difficulty")]
    [StringLength(2000)]
    public string? Difficulty { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}