// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the System preferences screen.</summary>
public sealed class ScreenSetupSystemPreferencesModel : ErpScreenModel
{
    [JsonPropertyName("systemLanguage")]
    [Display(Name = "System language")]
    [StringLength(2000)]
    public string? SystemLanguage { get; init; }

    [JsonPropertyName("timeZone")]
    [Display(Name = "Time zone")]
    [StringLength(2000)]
    public string? TimeZone { get; init; }

    [JsonPropertyName("dateFormat")]
    [Display(Name = "Date display format")]
    [StringLength(2000)]
    public string? DateFormat { get; init; }

    [JsonPropertyName("currency")]
    [Display(Name = "Currency & symbol")]
    [StringLength(2000)]
    public string? Currency { get; init; }

    [JsonPropertyName("attendanceMode")]
    [Display(Name = "Attendance mode")]
    [StringLength(2000)]
    public string? AttendanceMode { get; init; }

    [JsonPropertyName("adminTwoFactor")]
    [Display(Name = "2-factor auth for admin login")]
    public bool? AdminTwoFactor { get; init; }

}