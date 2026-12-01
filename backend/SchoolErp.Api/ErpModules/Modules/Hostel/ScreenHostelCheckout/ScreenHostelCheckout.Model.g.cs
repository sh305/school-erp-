// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Check-out & booking cancel screen.</summary>
public sealed class ScreenHostelCheckoutModel : ErpScreenModel
{
    [JsonPropertyName("studentId")]
    [Display(Name = "Student / booking ID")]
    [StringLength(2000)]
    [Required]
    public string? StudentId { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("checkOutDate")]
    [Display(Name = "Check-out date")]
    public DateTimeOffset? CheckOutDate { get; init; }

    [JsonPropertyName("reason")]
    [Display(Name = "Reason")]
    [StringLength(2000)]
    public string? Reason { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}