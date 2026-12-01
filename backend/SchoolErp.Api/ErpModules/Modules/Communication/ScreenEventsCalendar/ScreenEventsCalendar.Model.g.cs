// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Events calendar screen.</summary>
public sealed class ScreenEventsCalendarModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Event name")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Event date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("location")]
    [Display(Name = "Venue")]
    [StringLength(2000)]
    public string? Location { get; init; }

    [JsonPropertyName("audience")]
    [Display(Name = "Audience")]
    [StringLength(2000)]
    public string? Audience { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}