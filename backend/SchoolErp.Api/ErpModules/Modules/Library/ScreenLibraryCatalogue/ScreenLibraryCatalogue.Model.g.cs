// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Book catalogue screen.</summary>
public sealed class ScreenLibraryCatalogueModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Book title")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("author")]
    [Display(Name = "Author")]
    [StringLength(2000)]
    public string? Author { get; init; }

    [JsonPropertyName("isbn")]
    [Display(Name = "ISBN")]
    [StringLength(2000)]
    public string? Isbn { get; init; }

    [JsonPropertyName("copies")]
    [Display(Name = "Copies")]
    public decimal? Copies { get; init; }

    [JsonPropertyName("category")]
    [Display(Name = "Category")]
    [StringLength(2000)]
    public string? Category { get; init; }

}