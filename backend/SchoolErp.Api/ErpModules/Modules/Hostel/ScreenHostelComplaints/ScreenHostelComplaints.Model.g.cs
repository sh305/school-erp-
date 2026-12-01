// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Complaints screen.</summary>
public sealed class ScreenHostelComplaintsModel : ErpScreenModel
{
    [JsonPropertyName("complaintNumber")]
    [Display(Name = "Complaint number")]
    [StringLength(2000)]
    [Required]
    public string? ComplaintNumber { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    public string? StudentName { get; init; }

    [JsonPropertyName("roomNumber")]
    [Display(Name = "Room number")]
    [StringLength(2000)]
    public string? RoomNumber { get; init; }

    [JsonPropertyName("complaint")]
    [Display(Name = "Complaint")]
    [StringLength(2000)]
    [Required]
    public string? Complaint { get; init; }

    [JsonPropertyName("assignedTo")]
    [Display(Name = "Assigned to")]
    [StringLength(2000)]
    public string? AssignedTo { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}