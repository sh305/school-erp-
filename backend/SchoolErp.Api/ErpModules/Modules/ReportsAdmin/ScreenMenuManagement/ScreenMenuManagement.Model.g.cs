// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Menu & access setup screen.</summary>
public sealed class ScreenMenuManagementModel : ErpScreenModel
{
    [JsonPropertyName("menuName")]
    [Display(Name = "Menu name")]
    [StringLength(2000)]
    [Required]
    public string? MenuName { get; init; }

    [JsonPropertyName("parentMenu")]
    [Display(Name = "Parent menu")]
    [StringLength(2000)]
    public string? ParentMenu { get; init; }

    [JsonPropertyName("role")]
    [Display(Name = "Role")]
    [StringLength(2000)]
    public string? Role { get; init; }

    [JsonPropertyName("displayOrder")]
    [Display(Name = "Display order")]
    public decimal? DisplayOrder { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}