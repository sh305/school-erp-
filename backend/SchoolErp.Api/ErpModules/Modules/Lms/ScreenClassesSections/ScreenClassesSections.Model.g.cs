// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Classes & sections screen.</summary>
public sealed class ScreenClassesSectionsModel : ErpScreenModel
{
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

    [JsonPropertyName("classTeacher")]
    [Display(Name = "Class teacher")]
    [StringLength(2000)]
    public string? ClassTeacher { get; init; }

    [JsonPropertyName("room")]
    [Display(Name = "Room no.")]
    [StringLength(2000)]
    public string? Room { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

}