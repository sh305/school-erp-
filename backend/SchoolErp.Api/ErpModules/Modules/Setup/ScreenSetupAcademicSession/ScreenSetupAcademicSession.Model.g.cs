// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Academic year screen.</summary>
public sealed class ScreenSetupAcademicSessionModel : ErpScreenModel
{
    [JsonPropertyName("sessionTitle")]
    [Display(Name = "Academic year (e.g. 2025-26)")]
    [StringLength(2000)]
    [Required]
    public string? SessionTitle { get; init; }

    [JsonPropertyName("sessionCode")]
    [Display(Name = "Short code (e.g. AY25-26)")]
    [StringLength(2000)]
    [Required]
    public string? SessionCode { get; init; }

    [JsonPropertyName("sessionStartDate")]
    [Display(Name = "Start date")]
    [Required]
    public DateTimeOffset? SessionStartDate { get; init; }

    [JsonPropertyName("sessionEndDate")]
    [Display(Name = "End date")]
    [Required]
    public DateTimeOffset? SessionEndDate { get; init; }

    [JsonPropertyName("activeSession")]
    [Display(Name = "Set as current active year")]
    public bool? ActiveSession { get; init; }

}