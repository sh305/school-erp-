// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Leave requests screen.</summary>
public sealed class ScreenHostelLeaveRequestsModel : ErpScreenModel
{
    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    [Required]
    public string? StudentId { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("fromDate")]
    [Display(Name = "From")]
    public DateTimeOffset? FromDate { get; init; }

    [JsonPropertyName("toDate")]
    [Display(Name = "To")]
    public DateTimeOffset? ToDate { get; init; }

    [JsonPropertyName("reason")]
    [Display(Name = "Reason")]
    [StringLength(2000)]
    public string? Reason { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Approval status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}