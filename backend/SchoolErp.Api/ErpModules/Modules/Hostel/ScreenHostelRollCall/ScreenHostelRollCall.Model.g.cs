// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Daily roll call & leave screen.</summary>
public sealed class ScreenHostelRollCallModel : ErpScreenModel
{
    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    [Required]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("hostelName")]
    [Display(Name = "Hostel / house")]
    [StringLength(2000)]
    public string? HostelName { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("attendanceStatus")]
    [Display(Name = "Attendance status")]
    [StringLength(2000)]
    public string? AttendanceStatus { get; init; }

    [JsonPropertyName("remarks")]
    [Display(Name = "Leave / outpass note")]
    [StringLength(2000)]
    public string? Remarks { get; init; }

}