// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Payroll processing screen.</summary>
public sealed class ScreenPayrollProcessingModel : ErpScreenModel
{
    [JsonPropertyName("period")]
    [Display(Name = "Pay period")]
    [StringLength(2000)]
    [Required]
    public string? Period { get; init; }

    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("grossPay")]
    [Display(Name = "Gross pay")]
    public decimal? GrossPay { get; init; }

    [JsonPropertyName("deductions")]
    [Display(Name = "Deductions")]
    public decimal? Deductions { get; init; }

    [JsonPropertyName("netPay")]
    [Display(Name = "Net pay")]
    public decimal? NetPay { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}