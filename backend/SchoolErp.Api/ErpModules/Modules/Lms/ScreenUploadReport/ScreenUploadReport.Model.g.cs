// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Upload reports screen.</summary>
public sealed class ScreenUploadReportModel : ErpScreenModel
{
    [JsonPropertyName("reportName")]
    [Display(Name = "Report name")]
    [StringLength(2000)]
    [Required]
    public string? ReportName { get; init; }

    [JsonPropertyName("academicYear")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    public string? AcademicYear { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Report date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}