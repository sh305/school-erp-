// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Monthly payroll & payslips screen.</summary>
public sealed class ScreenPayrollProcessingModel : ErpScreenModel
{
    [JsonPropertyName("period")]
    [Display(Name = "Month / pay period")]
    [StringLength(2000)]
    [Required]
    public string? Period { get; init; }

    [JsonPropertyName("employeeName")]
    [Display(Name = "Staff name")]
    [StringLength(2000)]
    [Required]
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

    [JsonPropertyName("paymentDate")]
    [Display(Name = "Payment date")]
    public DateTimeOffset? PaymentDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}