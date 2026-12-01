// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Salary structures screen.</summary>
public sealed class ScreenSalaryStructuresModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Structure name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("designation")]
    [Display(Name = "Designation")]
    [StringLength(2000)]
    public string? Designation { get; init; }

    [JsonPropertyName("basicSalary")]
    [Display(Name = "Basic salary")]
    [Required]
    public decimal? BasicSalary { get; init; }

    [JsonPropertyName("allowance")]
    [Display(Name = "Allowances")]
    public decimal? Allowance { get; init; }

    [JsonPropertyName("deduction")]
    [Display(Name = "Deductions")]
    public decimal? Deduction { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}