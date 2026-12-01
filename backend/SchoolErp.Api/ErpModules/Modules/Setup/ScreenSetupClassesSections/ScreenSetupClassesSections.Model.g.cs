// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Classes & sections screen.</summary>
public sealed class ScreenSetupClassesSectionsModel : ErpScreenModel
{
    [JsonPropertyName("wing")]
    [Display(Name = "Select wing")]
    [StringLength(2000)]
    public string? Wing { get; init; }

    [JsonPropertyName("className")]
    [Display(Name = "Class / grade name")]
    [StringLength(2000)]
    [Required]
    public string? ClassName { get; init; }

    [JsonPropertyName("promotionOrder")]
    [Display(Name = "Numeric order (for promotion)")]
    [Required]
    public decimal? PromotionOrder { get; init; }

    [JsonPropertyName("sections")]
    [Display(Name = "Sections to assign")]
    [StringLength(2000)]
    public string? Sections { get; init; }

    [JsonPropertyName("sectionCapacity")]
    [Display(Name = "Max student capacity per section")]
    public decimal? SectionCapacity { get; init; }

    [JsonPropertyName("classTeacher")]
    [Display(Name = "Assign class teacher (Section A)")]
    [StringLength(2000)]
    public string? ClassTeacher { get; init; }

}