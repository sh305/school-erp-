// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Subjects screen.</summary>
public sealed class ScreenSubjectsModel : ErpScreenModel
{
    [JsonPropertyName("subjectCode")]
    [Display(Name = "Subject code")]
    [StringLength(2000)]
    [Required]
    public string? SubjectCode { get; init; }

    [JsonPropertyName("subjectName")]
    [Display(Name = "Subject name")]
    [StringLength(2000)]
    [Required]
    public string? SubjectName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Default teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}