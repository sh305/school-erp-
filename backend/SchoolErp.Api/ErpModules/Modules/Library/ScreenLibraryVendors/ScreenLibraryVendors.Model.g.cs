// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Book vendors screen.</summary>
public sealed class ScreenLibraryVendorsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Vendor name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("contactPerson")]
    [Display(Name = "Contact person")]
    [StringLength(2000)]
    public string? ContactPerson { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}