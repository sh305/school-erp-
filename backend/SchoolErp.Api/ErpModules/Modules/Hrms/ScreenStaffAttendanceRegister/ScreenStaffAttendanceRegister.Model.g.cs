// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Staff attendance register screen.</summary>
public sealed class ScreenStaffAttendanceRegisterModel : ErpScreenModel
{
    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    [Required]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("checkIn")]
    [Display(Name = "Check-in")]
    [StringLength(2000)]
    public string? CheckIn { get; init; }

    [JsonPropertyName("checkOut")]
    [Display(Name = "Check-out")]
    [StringLength(2000)]
    public string? CheckOut { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}