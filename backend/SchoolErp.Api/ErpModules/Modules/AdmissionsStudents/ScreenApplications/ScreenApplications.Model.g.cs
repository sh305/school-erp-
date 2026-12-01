// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Applications screen.</summary>
public sealed class ScreenApplicationsModel : ErpScreenModel
{
    [JsonPropertyName("applicationNumber")]
    [Display(Name = "Application number")]
    [StringLength(2000)]
    [Required]
    public string? ApplicationNumber { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("submittedOn")]
    [Display(Name = "Submitted on")]
    public DateTimeOffset? SubmittedOn { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}