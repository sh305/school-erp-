// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Book barcodes screen.</summary>
public sealed class ScreenLibraryBarcodesModel : ErpScreenModel
{
    [JsonPropertyName("bookTitle")]
    [Display(Name = "Book title")]
    [StringLength(2000)]
    [Required]
    public string? BookTitle { get; init; }

    [JsonPropertyName("accessNumber")]
    [Display(Name = "Access number")]
    [StringLength(2000)]
    public string? AccessNumber { get; init; }

    [JsonPropertyName("barcode")]
    [Display(Name = "Barcode")]
    [StringLength(2000)]
    public string? Barcode { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}