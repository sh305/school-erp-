// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Issue & return books screen.</summary>
public sealed class ScreenLibraryIssueModel : ErpScreenModel
{
    [JsonPropertyName("bookTitle")]
    [Display(Name = "Book title")]
    [StringLength(2000)]
    [Required]
    public string? BookTitle { get; init; }

    [JsonPropertyName("accessNumber")]
    [Display(Name = "Book code / accession no.")]
    [StringLength(2000)]
    public string? AccessNumber { get; init; }

    [JsonPropertyName("borrower")]
    [Display(Name = "Student / staff name")]
    [StringLength(2000)]
    [Required]
    public string? Borrower { get; init; }

    [JsonPropertyName("issuedOn")]
    [Display(Name = "Issued on")]
    public DateTimeOffset? IssuedOn { get; init; }

    [JsonPropertyName("dueDate")]
    [Display(Name = "Due date")]
    public DateTimeOffset? DueDate { get; init; }

    [JsonPropertyName("returnedOn")]
    [Display(Name = "Returned on")]
    public DateTimeOffset? ReturnedOn { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}