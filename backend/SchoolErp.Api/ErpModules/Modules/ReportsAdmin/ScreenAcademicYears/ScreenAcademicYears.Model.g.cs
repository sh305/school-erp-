// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Academic years & terms screen.</summary>
public sealed class ScreenAcademicYearsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Academic year")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("startDate")]
    [Display(Name = "Start date")]
    public DateTimeOffset? StartDate { get; init; }

    [JsonPropertyName("endDate")]
    [Display(Name = "End date")]
    public DateTimeOffset? EndDate { get; init; }

    [JsonPropertyName("currentTerm")]
    [Display(Name = "Current term")]
    [StringLength(2000)]
    public string? CurrentTerm { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}