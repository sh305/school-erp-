// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Student register screen.</summary>
public sealed class ScreenHostelStudentRegisterModel : ErpScreenModel
{
    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    [Required]
    public string? StudentId { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("guardianPhone")]
    [Display(Name = "Guardian phone")]
    [StringLength(2000)]
    public string? GuardianPhone { get; init; }

    [JsonPropertyName("hostelType")]
    [Display(Name = "Hostel type")]
    [StringLength(2000)]
    public string? HostelType { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}