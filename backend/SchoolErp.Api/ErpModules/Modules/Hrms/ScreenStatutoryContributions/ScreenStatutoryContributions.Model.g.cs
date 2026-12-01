// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the PF, ESI & tax screen.</summary>
public sealed class ScreenStatutoryContributionsModel : ErpScreenModel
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

    [JsonPropertyName("pf")]
    [Display(Name = "PF contribution")]
    public decimal? Pf { get; init; }

    [JsonPropertyName("esi")]
    [Display(Name = "ESI contribution")]
    public decimal? Esi { get; init; }

    [JsonPropertyName("tax")]
    [Display(Name = "Tax")]
    public decimal? Tax { get; init; }

}