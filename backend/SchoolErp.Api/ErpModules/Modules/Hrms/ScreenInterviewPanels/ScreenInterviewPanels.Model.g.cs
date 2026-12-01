// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Interview panels & candidates screen.</summary>
public sealed class ScreenInterviewPanelsModel : ErpScreenModel
{
    [JsonPropertyName("jobTitle")]
    [Display(Name = "Vacancy")]
    [StringLength(2000)]
    [Required]
    public string? JobTitle { get; init; }

    [JsonPropertyName("candidateName")]
    [Display(Name = "Candidate name")]
    [StringLength(2000)]
    [Required]
    public string? CandidateName { get; init; }

    [JsonPropertyName("interviewer")]
    [Display(Name = "Panel member")]
    [StringLength(2000)]
    public string? Interviewer { get; init; }

    [JsonPropertyName("interviewDate")]
    [Display(Name = "Interview date")]
    public DateTimeOffset? InterviewDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}