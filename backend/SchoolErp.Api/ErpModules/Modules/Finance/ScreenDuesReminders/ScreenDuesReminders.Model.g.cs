// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Pending dues screen.</summary>
public sealed class ScreenDuesRemindersModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("studentId")]
    [Display(Name = "Admission / ID no.")]
    [StringLength(2000)]
    public string? StudentId { get; init; }

    [JsonPropertyName("amountDue")]
    [Display(Name = "Amount due")]
    [Required]
    public decimal? AmountDue { get; init; }

    [JsonPropertyName("dueDate")]
    [Display(Name = "Due date")]
    public DateTimeOffset? DueDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}