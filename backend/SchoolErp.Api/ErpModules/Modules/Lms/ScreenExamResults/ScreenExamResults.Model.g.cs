// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Marks & report cards screen.</summary>
public sealed class ScreenExamResultsModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("examName")]
    [Display(Name = "Exam name")]
    [StringLength(2000)]
    public string? ExamName { get; init; }

    [JsonPropertyName("term")]
    [Display(Name = "Term")]
    [StringLength(2000)]
    public string? Term { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("marks")]
    [Display(Name = "Marks")]
    public decimal? Marks { get; init; }

    [JsonPropertyName("overallGrade")]
    [Display(Name = "Grade / result")]
    [StringLength(2000)]
    public string? OverallGrade { get; init; }

}