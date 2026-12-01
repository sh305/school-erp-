// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Employee loans & advances screen.</summary>
public sealed class ScreenEmployeeLoansModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("loanType")]
    [Display(Name = "Loan / advance type")]
    [StringLength(2000)]
    public string? LoanType { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("installment")]
    [Display(Name = "Monthly installment")]
    public decimal? Installment { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}