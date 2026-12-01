// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Attendance report screen.</summary>
public sealed class ScreenAttendanceReportModel : ErpScreenModel
{
    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("section")]
    [Display(Name = "Section")]
    [StringLength(2000)]
    public string? Section { get; init; }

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