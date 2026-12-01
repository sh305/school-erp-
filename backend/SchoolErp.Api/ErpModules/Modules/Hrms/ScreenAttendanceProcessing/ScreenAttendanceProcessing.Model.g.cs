// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Monthly attendance processing screen.</summary>
public sealed class ScreenAttendanceProcessingModel : ErpScreenModel
{
    [JsonPropertyName("period")]
    [Display(Name = "Month / period")]
    [StringLength(2000)]
    [Required]
    public string? Period { get; init; }

    [JsonPropertyName("department")]
    [Display(Name = "Department")]
    [StringLength(2000)]
    public string? Department { get; init; }

    [JsonPropertyName("workingDays")]
    [Display(Name = "Working days")]
    public decimal? WorkingDays { get; init; }

    [JsonPropertyName("processedOn")]
    [Display(Name = "Processed on")]
    public DateTimeOffset? ProcessedOn { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}