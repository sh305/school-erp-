// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Salary register screen.</summary>
public sealed class ScreenSalaryRegisterModel : ErpScreenModel
{
    [JsonPropertyName("period")]
    [Display(Name = "Pay period")]
    [StringLength(2000)]
    [Required]
    public string? Period { get; init; }

    [JsonPropertyName("department")]
    [Display(Name = "Department")]
    [StringLength(2000)]
    public string? Department { get; init; }

    [JsonPropertyName("employeeCount")]
    [Display(Name = "Employees")]
    public decimal? EmployeeCount { get; init; }

    [JsonPropertyName("totalPay")]
    [Display(Name = "Total salary")]
    public decimal? TotalPay { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}