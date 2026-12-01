// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Student directory screen.</summary>
public sealed class ScreenStudentDirectoryModel : ErpScreenModel
{
    [JsonPropertyName("studentNumber")]
    [Display(Name = "Admission / ID no.")]
    [StringLength(2000)]
    [Required]
    public string? StudentNumber { get; init; }

    [JsonPropertyName("fullName")]
    [Display(Name = "Student full name")]
    [StringLength(2000)]
    [Required]
    public string? FullName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("guardian")]
    [Display(Name = "Parent / guardian name")]
    [StringLength(2000)]
    public string? Guardian { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Parent phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("branch")]
    [Display(Name = "Branch / campus")]
    [StringLength(2000)]
    public string? Branch { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}