// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Visitor log screen.</summary>
public sealed class ScreenHostelVisitorsModel : ErpScreenModel
{
    [JsonPropertyName("visitorName")]
    [Display(Name = "Visitor name")]
    [StringLength(2000)]
    [Required]
    public string? VisitorName { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Visiting student")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("relationship")]
    [Display(Name = "Relationship")]
    [StringLength(2000)]
    public string? Relationship { get; init; }

    [JsonPropertyName("checkIn")]
    [Display(Name = "Check-in")]
    [StringLength(2000)]
    public string? CheckIn { get; init; }

    [JsonPropertyName("checkOut")]
    [Display(Name = "Check-out")]
    [StringLength(2000)]
    public string? CheckOut { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}