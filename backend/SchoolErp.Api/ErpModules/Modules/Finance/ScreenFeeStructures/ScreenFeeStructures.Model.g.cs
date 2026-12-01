// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Fee plans screen.</summary>
public sealed class ScreenFeeStructuresModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Fee plan name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Amount")]
    [Required]
    public decimal? Amount { get; init; }

    [JsonPropertyName("dueDate")]
    [Display(Name = "Due date")]
    public DateTimeOffset? DueDate { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("branch")]
    [Display(Name = "Branch / campus")]
    [StringLength(2000)]
    public string? Branch { get; init; }

}