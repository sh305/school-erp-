// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Visitors & gate log screen.</summary>
public sealed class ScreenVisitorManagementModel : ErpScreenModel
{
    [JsonPropertyName("visitorName")]
    [Display(Name = "Visitor name")]
    [StringLength(2000)]
    [Required]
    public string? VisitorName { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("purpose")]
    [Display(Name = "Purpose")]
    [StringLength(2000)]
    public string? Purpose { get; init; }

    [JsonPropertyName("personToVisit")]
    [Display(Name = "Whom to meet")]
    [StringLength(2000)]
    public string? PersonToVisit { get; init; }

    [JsonPropertyName("checkIn")]
    [Display(Name = "Check-in time")]
    [StringLength(2000)]
    public string? CheckIn { get; init; }

    [JsonPropertyName("checkOut")]
    [Display(Name = "Check-out time")]
    [StringLength(2000)]
    public string? CheckOut { get; init; }

}