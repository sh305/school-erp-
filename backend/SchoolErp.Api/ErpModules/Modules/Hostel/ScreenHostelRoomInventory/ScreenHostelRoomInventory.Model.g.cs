// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Room inventory screen.</summary>
public sealed class ScreenHostelRoomInventoryModel : ErpScreenModel
{
    [JsonPropertyName("itemName")]
    [Display(Name = "Item name")]
    [StringLength(2000)]
    [Required]
    public string? ItemName { get; init; }

    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("quantity")]
    [Display(Name = "Quantity")]
    public decimal? Quantity { get; init; }

    [JsonPropertyName("condition")]
    [Display(Name = "Condition")]
    [StringLength(2000)]
    public string? Condition { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}