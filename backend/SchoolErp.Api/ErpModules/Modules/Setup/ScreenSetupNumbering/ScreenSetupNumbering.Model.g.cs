// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Prefix & numbering screen.</summary>
public sealed class ScreenSetupNumberingModel : ErpScreenModel
{
    [JsonPropertyName("entityType")]
    [Display(Name = "Document / entity type")]
    [StringLength(2000)]
    public string? EntityType { get; init; }

    [JsonPropertyName("prefixFormat")]
    [Display(Name = "Prefix format")]
    [StringLength(2000)]
    [Required]
    public string? PrefixFormat { get; init; }

    [JsonPropertyName("startingSequence")]
    [Display(Name = "Starting sequence number")]
    [Required]
    public decimal? StartingSequence { get; init; }

    [JsonPropertyName("zeroPadding")]
    [Display(Name = "Zero padding digits")]
    [StringLength(2000)]
    public string? ZeroPadding { get; init; }

    [JsonPropertyName("resetEverySession")]
    [Display(Name = "Reset counter every session")]
    public bool? ResetEverySession { get; init; }

    [JsonPropertyName("feeReceiptPrefix")]
    [Display(Name = "Fee receipt prefix")]
    [StringLength(2000)]
    public string? FeeReceiptPrefix { get; init; }

}