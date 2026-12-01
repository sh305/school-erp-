// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Library transactions screen.</summary>
public sealed class ScreenLibraryTransactionsModel : ErpScreenModel
{
    [JsonPropertyName("transactionType")]
    [Display(Name = "Transaction type")]
    [StringLength(2000)]
    [Required]
    public string? TransactionType { get; init; }

    [JsonPropertyName("bookTitle")]
    [Display(Name = "Book title")]
    [StringLength(2000)]
    public string? BookTitle { get; init; }

    [JsonPropertyName("borrower")]
    [Display(Name = "Student / staff")]
    [StringLength(2000)]
    public string? Borrower { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Transaction date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}