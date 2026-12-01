// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Classes & sections screen.</summary>
public sealed class ScreenSetupClassesSectionsModel : ErpScreenModel
{
    [JsonPropertyName("className")]
    [Display(Name = "Class / grade name")]
    [StringLength(2000)]
    [Required]
    public string? ClassName { get; init; }

    [JsonPropertyName("promotionOrder")]
    [Display(Name = "Order number (1, 2, 3...)")]
    [Required]
    public decimal? PromotionOrder { get; init; }

    [JsonPropertyName("sections")]
    [Display(Name = "Sections (e.g. A, B, C)")]
    [StringLength(2000)]
    public string? Sections { get; init; }

    [JsonPropertyName("sectionCapacity")]
    [Display(Name = "Max students per section")]
    public decimal? SectionCapacity { get; init; }

    [JsonPropertyName("branch")]
    [Display(Name = "Branch / campus")]
    [StringLength(2000)]
    public string? Branch { get; init; }

}