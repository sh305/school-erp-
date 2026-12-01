// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Room transfer screen.</summary>
public sealed class ScreenHostelRoomTransferModel : ErpScreenModel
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

    [JsonPropertyName("fromRoom")]
    [Display(Name = "Current room")]
    [StringLength(2000)]
    public string? FromRoom { get; init; }

    [JsonPropertyName("toRoom")]
    [Display(Name = "New room")]
    [StringLength(2000)]
    [Required]
    public string? ToRoom { get; init; }

    [JsonPropertyName("transferDate")]
    [Display(Name = "Transfer date")]
    public DateTimeOffset? TransferDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Approval status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}