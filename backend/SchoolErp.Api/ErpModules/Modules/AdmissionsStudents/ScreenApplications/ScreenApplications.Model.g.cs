// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Applications & enrollment screen.</summary>
public sealed class ScreenApplicationsModel : ErpScreenModel
{
    [JsonPropertyName("applicationNumber")]
    [Display(Name = "Application no.")]
    [StringLength(2000)]
    [Required]
    public string? ApplicationNumber { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class applying for")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("interviewDate")]
    [Display(Name = "Interaction / test date")]
    public DateTimeOffset? InterviewDate { get; init; }

    [JsonPropertyName("branch")]
    [Display(Name = "Branch / campus")]
    [StringLength(2000)]
    public string? Branch { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}