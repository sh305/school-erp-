// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Study materials screen.</summary>
public sealed class ScreenStudyMaterialsModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Material title")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("validUntil")]
    [Display(Name = "Available until")]
    public DateTimeOffset? ValidUntil { get; init; }

}