// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Notices & announcements screen.</summary>
public sealed class ScreenNoticesModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Notice title")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("audience")]
    [Display(Name = "Send to")]
    [StringLength(2000)]
    public string? Audience { get; init; }

    [JsonPropertyName("publishDate")]
    [Display(Name = "Publish date")]
    public DateTimeOffset? PublishDate { get; init; }

    [JsonPropertyName("expiryDate")]
    [Display(Name = "Valid until")]
    public DateTimeOffset? ExpiryDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}