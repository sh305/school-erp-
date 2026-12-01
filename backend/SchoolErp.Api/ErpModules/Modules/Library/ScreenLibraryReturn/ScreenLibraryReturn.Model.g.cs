// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Book returns screen.</summary>
public sealed class ScreenLibraryReturnModel : ErpScreenModel
{
    [JsonPropertyName("bookTitle")]
    [Display(Name = "Book title")]
    [StringLength(2000)]
    [Required]
    public string? BookTitle { get; init; }

    [JsonPropertyName("accessNumber")]
    [Display(Name = "Book access number")]
    [StringLength(2000)]
    public string? AccessNumber { get; init; }

    [JsonPropertyName("borrower")]
    [Display(Name = "Student / staff")]
    [StringLength(2000)]
    public string? Borrower { get; init; }

    [JsonPropertyName("returnedOn")]
    [Display(Name = "Returned on")]
    public DateTimeOffset? ReturnedOn { get; init; }

    [JsonPropertyName("condition")]
    [Display(Name = "Book condition")]
    [StringLength(2000)]
    public string? Condition { get; init; }

}