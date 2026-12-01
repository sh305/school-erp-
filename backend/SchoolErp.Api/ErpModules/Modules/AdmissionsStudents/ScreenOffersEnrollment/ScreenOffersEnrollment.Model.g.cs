// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Offers & enrollment screen.</summary>
public sealed class ScreenOffersEnrollmentModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("offerDate")]
    [Display(Name = "Offer date")]
    public DateTimeOffset? OfferDate { get; init; }

    [JsonPropertyName("enrollmentNumber")]
    [Display(Name = "Enrollment number")]
    [StringLength(2000)]
    public string? EnrollmentNumber { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}