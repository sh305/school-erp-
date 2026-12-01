// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Pickup change requests screen.</summary>
public sealed class ScreenTransportChangeRequestsModel : ErpScreenModel
{
    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    [Required]
    public string? StudentId { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("currentStop")]
    [Display(Name = "Current stop")]
    [StringLength(2000)]
    public string? CurrentStop { get; init; }

    [JsonPropertyName("requestedStop")]
    [Display(Name = "Requested stop")]
    [StringLength(2000)]
    [Required]
    public string? RequestedStop { get; init; }

    [JsonPropertyName("requestedOn")]
    [Display(Name = "Request date")]
    public DateTimeOffset? RequestedOn { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Approval status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}