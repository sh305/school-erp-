// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Fee collection & receipts screen.</summary>
public sealed class ScreenFeeCollectionModel : ErpScreenModel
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

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Amount paid")]
    [Required]
    public decimal? Amount { get; init; }

    [JsonPropertyName("paymentDate")]
    [Display(Name = "Payment date")]
    public DateTimeOffset? PaymentDate { get; init; }

    [JsonPropertyName("paymentMethod")]
    [Display(Name = "Payment method")]
    [StringLength(2000)]
    public string? PaymentMethod { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}