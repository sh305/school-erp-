// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the School defaults & prefixes screen.</summary>
public sealed class ScreenSetupSystemPreferencesModel : ErpScreenModel
{
    [JsonPropertyName("systemLanguage")]
    [Display(Name = "Language")]
    [StringLength(2000)]
    public string? SystemLanguage { get; init; }

    [JsonPropertyName("currency")]
    [Display(Name = "Currency")]
    [StringLength(2000)]
    public string? Currency { get; init; }

    [JsonPropertyName("dateFormat")]
    [Display(Name = "Date format")]
    [StringLength(2000)]
    public string? DateFormat { get; init; }

    [JsonPropertyName("attendanceMode")]
    [Display(Name = "Attendance mode")]
    [StringLength(2000)]
    public string? AttendanceMode { get; init; }

    [JsonPropertyName("weeklyOffDays")]
    [Display(Name = "Weekly off days")]
    [StringLength(2000)]
    public string? WeeklyOffDays { get; init; }

    [JsonPropertyName("admissionPrefix")]
    [Display(Name = "Admission no. prefix (e.g. ADM-)")]
    [StringLength(2000)]
    public string? AdmissionPrefix { get; init; }

    [JsonPropertyName("feeReceiptPrefix")]
    [Display(Name = "Fee receipt prefix (e.g. REC-)")]
    [StringLength(2000)]
    public string? FeeReceiptPrefix { get; init; }

}