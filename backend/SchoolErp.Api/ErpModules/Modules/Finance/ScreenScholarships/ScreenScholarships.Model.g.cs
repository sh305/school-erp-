// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Scholarships & concessions screen.</summary>
public sealed class ScreenScholarshipsModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("program")]
    [Display(Name = "Concession / scholarship")]
    [StringLength(2000)]
    public string? Program { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Discount amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}