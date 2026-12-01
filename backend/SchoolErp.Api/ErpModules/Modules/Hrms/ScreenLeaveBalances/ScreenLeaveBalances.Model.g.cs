// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Leave balances screen.</summary>
public sealed class ScreenLeaveBalancesModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("leaveType")]
    [Display(Name = "Leave type")]
    [StringLength(2000)]
    public string? LeaveType { get; init; }

    [JsonPropertyName("openingBalance")]
    [Display(Name = "Opening balance")]
    public decimal? OpeningBalance { get; init; }

    [JsonPropertyName("used")]
    [Display(Name = "Used")]
    public decimal? Used { get; init; }

    [JsonPropertyName("remaining")]
    [Display(Name = "Remaining")]
    public decimal? Remaining { get; init; }

}