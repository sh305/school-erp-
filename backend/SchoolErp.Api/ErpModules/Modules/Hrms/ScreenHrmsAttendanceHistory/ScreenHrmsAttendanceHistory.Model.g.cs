// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Staff attendance history screen.</summary>
public sealed class ScreenHrmsAttendanceHistoryModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee")]
    [StringLength(2000)]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("fromDate")]
    [Display(Name = "From date")]
    public DateTimeOffset? FromDate { get; init; }

    [JsonPropertyName("toDate")]
    [Display(Name = "To date")]
    public DateTimeOffset? ToDate { get; init; }

}