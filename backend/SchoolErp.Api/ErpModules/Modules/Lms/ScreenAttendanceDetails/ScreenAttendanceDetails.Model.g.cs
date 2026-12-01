// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Attendance details screen.</summary>
public sealed class ScreenAttendanceDetailsModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    public string? StudentId { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("fromDate")]
    [Display(Name = "From")]
    public DateTimeOffset? FromDate { get; init; }

    [JsonPropertyName("toDate")]
    [Display(Name = "To")]
    public DateTimeOffset? ToDate { get; init; }

}