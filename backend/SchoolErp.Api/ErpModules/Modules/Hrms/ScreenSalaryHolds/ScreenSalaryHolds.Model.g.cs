// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Salary holds screen.</summary>
public sealed class ScreenSalaryHoldsModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("period")]
    [Display(Name = "Pay period")]
    [StringLength(2000)]
    public string? Period { get; init; }

    [JsonPropertyName("reason")]
    [Display(Name = "Reason")]
    [StringLength(2000)]
    public string? Reason { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Held amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}