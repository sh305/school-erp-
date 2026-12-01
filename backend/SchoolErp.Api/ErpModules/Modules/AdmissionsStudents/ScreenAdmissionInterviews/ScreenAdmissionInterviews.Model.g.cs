// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Admission interviews screen.</summary>
public sealed class ScreenAdmissionInterviewsModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("interviewDate")]
    [Display(Name = "Interview date")]
    public DateTimeOffset? InterviewDate { get; init; }

    [JsonPropertyName("interviewer")]
    [Display(Name = "Interviewer")]
    [StringLength(2000)]
    public string? Interviewer { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}