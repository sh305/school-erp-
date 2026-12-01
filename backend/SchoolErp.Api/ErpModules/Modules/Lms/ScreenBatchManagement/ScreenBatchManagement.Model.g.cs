// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Class & batch management screen.</summary>
public sealed class ScreenBatchManagementModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Class / batch name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}