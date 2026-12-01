// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Guest house billing screen.</summary>
public sealed class ScreenHostelGuestBillingModel : ErpScreenModel
{
    [JsonPropertyName("bookingNumber")]
    [Display(Name = "Booking number")]
    [StringLength(2000)]
    [Required]
    public string? BookingNumber { get; init; }

    [JsonPropertyName("guestName")]
    [Display(Name = "Guest name")]
    [StringLength(2000)]
    public string? GuestName { get; init; }

    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Amount")]
    public decimal? Amount { get; init; }

    [JsonPropertyName("paymentStatus")]
    [Display(Name = "Payment status")]
    [StringLength(2000)]
    public string? PaymentStatus { get; init; }

}