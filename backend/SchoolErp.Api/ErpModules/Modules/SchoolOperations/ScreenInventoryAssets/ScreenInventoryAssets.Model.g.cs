// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Inventory & assets screen.</summary>
public sealed class ScreenInventoryAssetsModel : ErpScreenModel
{
    [JsonPropertyName("itemName")]
    [Display(Name = "Item name")]
    [StringLength(2000)]
    [Required]
    public string? ItemName { get; init; }

    [JsonPropertyName("category")]
    [Display(Name = "Category")]
    [StringLength(2000)]
    public string? Category { get; init; }

    [JsonPropertyName("quantity")]
    [Display(Name = "Quantity")]
    public decimal? Quantity { get; init; }

    [JsonPropertyName("location")]
    [Display(Name = "Location / room")]
    [StringLength(2000)]
    public string? Location { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}