// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Student room allotment screen.</summary>
public sealed class ScreenHostelAllotmentModel : ErpScreenModel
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

    [JsonPropertyName("houseName")]
    [Display(Name = "Hostel / house")]
    [StringLength(2000)]
    [Required]
    public string? HouseName { get; init; }

    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    [Required]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("bedNumber")]
    [Display(Name = "Bed no.")]
    [StringLength(2000)]
    public string? BedNumber { get; init; }

    [JsonPropertyName("allotmentDate")]
    [Display(Name = "Allotment date")]
    public DateTimeOffset? AllotmentDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}