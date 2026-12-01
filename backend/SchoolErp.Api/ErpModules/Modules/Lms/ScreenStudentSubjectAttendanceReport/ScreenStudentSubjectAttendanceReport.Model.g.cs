// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Subject-wise attendance report screen.</summary>
public sealed class ScreenStudentSubjectAttendanceReportModel : ErpScreenModel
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

    [JsonPropertyName("period")]
    [Display(Name = "Period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}