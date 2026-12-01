// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Mess, visitors & notices screen.</summary>
public sealed class ScreenHostelMessModel : ErpScreenModel
{
    [JsonPropertyName("planName")]
    [Display(Name = "Meal plan / notice title")]
    [StringLength(2000)]
    [Required]
    public string? PlanName { get; init; }

    [JsonPropertyName("hostelName")]
    [Display(Name = "Hostel / house")]
    [StringLength(2000)]
    public string? HostelName { get; init; }

    [JsonPropertyName("mealType")]
    [Display(Name = "Meal / entry type")]
    [StringLength(2000)]
    public string? MealType { get; init; }

    [JsonPropertyName("effectiveFrom")]
    [Display(Name = "Date")]
    public DateTimeOffset? EffectiveFrom { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}