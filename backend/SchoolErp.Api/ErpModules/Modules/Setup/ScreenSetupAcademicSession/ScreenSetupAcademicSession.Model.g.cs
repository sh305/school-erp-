// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Academic year / session screen.</summary>
public sealed class ScreenSetupAcademicSessionModel : ErpScreenModel
{
    [JsonPropertyName("sessionTitle")]
    [Display(Name = "Session title / name")]
    [StringLength(2000)]
    [Required]
    public string? SessionTitle { get; init; }

    [JsonPropertyName("sessionCode")]
    [Display(Name = "Session code")]
    [StringLength(2000)]
    [Required]
    public string? SessionCode { get; init; }

    [JsonPropertyName("sessionStartDate")]
    [Display(Name = "Session start date")]
    [Required]
    public DateTimeOffset? SessionStartDate { get; init; }

    [JsonPropertyName("sessionEndDate")]
    [Display(Name = "Session end date")]
    [Required]
    public DateTimeOffset? SessionEndDate { get; init; }

    [JsonPropertyName("activeSession")]
    [Display(Name = "Set as current active session")]
    public bool? ActiveSession { get; init; }

    [JsonPropertyName("lockPreviousSession")]
    [Display(Name = "Lock previous session editing")]
    public bool? LockPreviousSession { get; init; }

}