// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Categories & subcategories screen.</summary>
public sealed class ScreenLibraryCategoriesModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Category name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("parentCategory")]
    [Display(Name = "Parent category")]
    [StringLength(2000)]
    public string? ParentCategory { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Description")]
    [StringLength(2000)]
    public string? Description { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}