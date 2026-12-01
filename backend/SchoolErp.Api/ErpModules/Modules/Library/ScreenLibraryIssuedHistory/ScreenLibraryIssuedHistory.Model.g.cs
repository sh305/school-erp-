// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Issued books & overdue list screen.</summary>
public sealed class ScreenLibraryIssuedHistoryModel : ErpScreenModel
{
    [JsonPropertyName("accessNumber")]
    [Display(Name = "Access number")]
    [StringLength(2000)]
    [Required]
    public string? AccessNumber { get; init; }

    [JsonPropertyName("bookTitle")]
    [Display(Name = "Book title")]
    [StringLength(2000)]
    public string? BookTitle { get; init; }

    [JsonPropertyName("borrower")]
    [Display(Name = "Member name")]
    [StringLength(2000)]
    public string? Borrower { get; init; }

    [JsonPropertyName("dueDate")]
    [Display(Name = "Due date")]
    public DateTimeOffset? DueDate { get; init; }

    [JsonPropertyName("fineAmount")]
    [Display(Name = "Fine amount")]
    public decimal? FineAmount { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}