// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Student transport allocation screen.</summary>
public sealed class ScreenTransportStudentAllocationModel : ErpScreenModel
{
    [JsonPropertyName("studentId")]
    [Display(Name = "Student ID")]
    [StringLength(2000)]
    [Required]
    public string? StudentId { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("routeName")]
    [Display(Name = "Route name")]
    [StringLength(2000)]
    [Required]
    public string? RouteName { get; init; }

    [JsonPropertyName("pickupPoint")]
    [Display(Name = "Pickup point")]
    [StringLength(2000)]
    public string? PickupPoint { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}