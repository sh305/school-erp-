// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the User Special Overrides screen.</summary>
public sealed class ScreenUserPermissionOverridesModel : ErpScreenModel
{
    [JsonPropertyName("userName")]
    [Display(Name = "Select user")]
    [StringLength(2000)]
    [Required]
    public string? UserName { get; init; }

    [JsonPropertyName("baseRole")]
    [Display(Name = "Base role")]
    [StringLength(2000)]
    public string? BaseRole { get; init; }

    [JsonPropertyName("menuFeature")]
    [Display(Name = "Menu / feature")]
    [StringLength(2000)]
    public string? MenuFeature { get; init; }

    [JsonPropertyName("overrideAction")]
    [Display(Name = "Override action")]
    [StringLength(2000)]
    public string? OverrideAction { get; init; }

    [JsonPropertyName("validUntil")]
    [Display(Name = "Valid until (optional)")]
    public DateTimeOffset? ValidUntil { get; init; }

    [JsonPropertyName("reason")]
    [Display(Name = "Reason / approval note")]
    [StringLength(2000)]
    [Required]
    public string? Reason { get; init; }

}