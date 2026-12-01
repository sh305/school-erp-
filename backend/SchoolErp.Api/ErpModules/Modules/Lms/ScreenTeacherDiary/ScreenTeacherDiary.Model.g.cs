// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Teacher diary screen.</summary>
public sealed class ScreenTeacherDiaryModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("title")]
    [Display(Name = "Topic covered")]
    [StringLength(2000)]
    public string? Title { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Notes")]
    [StringLength(2000)]
    public string? Description { get; init; }

}