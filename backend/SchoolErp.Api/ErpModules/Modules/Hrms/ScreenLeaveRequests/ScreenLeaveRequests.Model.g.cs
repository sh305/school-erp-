// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Leave requests & balances screen.</summary>
public sealed class ScreenLeaveRequestsModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Staff name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("leaveType")]
    [Display(Name = "Leave type")]
    [StringLength(2000)]
    public string? LeaveType { get; init; }

    [JsonPropertyName("fromDate")]
    [Display(Name = "From")]
    public DateTimeOffset? FromDate { get; init; }

    [JsonPropertyName("toDate")]
    [Display(Name = "To")]
    public DateTimeOffset? ToDate { get; init; }

    [JsonPropertyName("remaining")]
    [Display(Name = "Remaining balance")]
    public decimal? Remaining { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Approval status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}