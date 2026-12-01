// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Allowances & deductions screen.</summary>
public sealed class ScreenAllowancesDeductionsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Component name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("type")]
    [Display(Name = "Allowance or deduction")]
    [StringLength(2000)]
    public string? Type { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee")]
    [StringLength(2000)]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}