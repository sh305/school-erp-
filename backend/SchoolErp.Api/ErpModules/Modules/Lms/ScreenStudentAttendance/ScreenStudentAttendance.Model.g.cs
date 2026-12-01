// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Student attendance screen.</summary>
public sealed class ScreenStudentAttendanceModel : ErpScreenModel
{
    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    [Required]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    [Required]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Attendance status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}