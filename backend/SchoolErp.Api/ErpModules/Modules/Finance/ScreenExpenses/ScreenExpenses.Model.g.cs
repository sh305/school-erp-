// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Expenses & purchases screen.</summary>
public sealed class ScreenExpensesModel : ErpScreenModel
{
    [JsonPropertyName("description")]
    [Display(Name = "Expense description")]
    [StringLength(2000)]
    [Required]
    public string? Description { get; init; }

    [JsonPropertyName("category")]
    [Display(Name = "Category")]
    [StringLength(2000)]
    public string? Category { get; init; }

    [JsonPropertyName("amount")]
    [Display(Name = "Amount")]
    [Required]
    public decimal? Amount { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("vendor")]
    [Display(Name = "Paid to / vendor")]
    [StringLength(2000)]
    public string? Vendor { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}