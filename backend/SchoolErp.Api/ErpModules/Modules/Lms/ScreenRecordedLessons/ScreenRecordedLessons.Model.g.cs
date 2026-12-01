// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Recorded lessons (Video) screen.</summary>
public sealed class ScreenRecordedLessonsModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Lesson title")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    [Required]
    public string? Section { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    [Required]
    public string? Subject { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Description")]
    [StringLength(2000)]
    public string? Description { get; init; }

}