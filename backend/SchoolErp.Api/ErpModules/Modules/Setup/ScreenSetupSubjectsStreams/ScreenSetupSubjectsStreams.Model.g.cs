// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Subjects screen.</summary>
public sealed class ScreenSetupSubjectsStreamsModel : ErpScreenModel
{
    [JsonPropertyName("subjectName")]
    [Display(Name = "Subject name")]
    [StringLength(2000)]
    [Required]
    public string? SubjectName { get; init; }

    [JsonPropertyName("subjectCode")]
    [Display(Name = "Subject code")]
    [StringLength(2000)]
    [Required]
    public string? SubjectCode { get; init; }

    [JsonPropertyName("subjectType")]
    [Display(Name = "Subject type")]
    [StringLength(2000)]
    public string? SubjectType { get; init; }

    [JsonPropertyName("subjectCategory")]
    [Display(Name = "Category")]
    [StringLength(2000)]
    public string? SubjectCategory { get; init; }

    [JsonPropertyName("applicableStream")]
    [Display(Name = "Stream (for 11th–12th)")]
    [StringLength(2000)]
    public string? ApplicableStream { get; init; }

    [JsonPropertyName("includeInGpa")]
    [Display(Name = "Include in report card")]
    public bool? IncludeInGpa { get; init; }

}