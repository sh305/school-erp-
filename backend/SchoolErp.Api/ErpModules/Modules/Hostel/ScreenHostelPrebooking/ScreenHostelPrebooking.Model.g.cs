// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Guest pre-booking screen.</summary>
public sealed class ScreenHostelPrebookingModel : ErpScreenModel
{
    [JsonPropertyName("guestName")]
    [Display(Name = "Guest name")]
    [StringLength(2000)]
    [Required]
    public string? GuestName { get; init; }

    [JsonPropertyName("hostName")]
    [Display(Name = "Host / department")]
    [StringLength(2000)]
    public string? HostName { get; init; }

    [JsonPropertyName("bookingFrom")]
    [Display(Name = "From")]
    public DateTimeOffset? BookingFrom { get; init; }

    [JsonPropertyName("bookingUntil")]
    [Display(Name = "Until")]
    public DateTimeOffset? BookingUntil { get; init; }

    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}