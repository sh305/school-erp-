// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Teacher present report screen.</summary>
public sealed class ScreenTeacherPresentReportModel : ErpScreenModel
{
    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    public string? Teacher { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Attendance status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}