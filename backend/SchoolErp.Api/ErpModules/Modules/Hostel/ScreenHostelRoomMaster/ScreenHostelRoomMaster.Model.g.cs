// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Rooms & beds screen.</summary>
public sealed class ScreenHostelRoomMasterModel : ErpScreenModel
{
    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    [Required]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("houseName")]
    [Display(Name = "Hostel / house")]
    [StringLength(2000)]
    [Required]
    public string? HouseName { get; init; }

    [JsonPropertyName("floor")]
    [Display(Name = "Floor")]
    [StringLength(2000)]
    public string? Floor { get; init; }

    [JsonPropertyName("capacity")]
    [Display(Name = "Bed capacity")]
    public decimal? Capacity { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}