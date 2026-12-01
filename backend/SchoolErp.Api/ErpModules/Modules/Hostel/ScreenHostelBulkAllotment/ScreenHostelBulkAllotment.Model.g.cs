// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Bulk allotment screen.</summary>
public sealed class ScreenHostelBulkAllotmentModel : ErpScreenModel
{
    [JsonPropertyName("studentIds")]
    [Display(Name = "Student IDs")]
    [StringLength(2000)]
    [Required]
    public string? StudentIds { get; init; }

    [JsonPropertyName("houseName")]
    [Display(Name = "Hostel / house")]
    [StringLength(2000)]
    [Required]
    public string? HouseName { get; init; }

    [JsonPropertyName("roomType")]
    [Display(Name = "Room type")]
    [StringLength(2000)]
    public string? RoomType { get; init; }

    [JsonPropertyName("allotmentDate")]
    [Display(Name = "Allotment date")]
    public DateTimeOffset? AllotmentDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}