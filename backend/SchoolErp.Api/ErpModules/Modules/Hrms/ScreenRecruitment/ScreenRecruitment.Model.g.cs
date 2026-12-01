// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Recruitment & vacancies screen.</summary>
public sealed class ScreenRecruitmentModel : ErpScreenModel
{
    [JsonPropertyName("jobTitle")]
    [Display(Name = "Job title")]
    [StringLength(2000)]
    [Required]
    public string? JobTitle { get; init; }

    [JsonPropertyName("department")]
    [Display(Name = "Department")]
    [StringLength(2000)]
    public string? Department { get; init; }

    [JsonPropertyName("openings")]
    [Display(Name = "Open positions")]
    public decimal? Openings { get; init; }

    [JsonPropertyName("closingDate")]
    [Display(Name = "Closing date")]
    public DateTimeOffset? ClosingDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}