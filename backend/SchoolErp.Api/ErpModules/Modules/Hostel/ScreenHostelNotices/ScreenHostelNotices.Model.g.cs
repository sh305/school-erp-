// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Notices screen.</summary>
public sealed class ScreenHostelNoticesModel : ErpScreenModel
{
    [JsonPropertyName("title")]
    [Display(Name = "Notice title")]
    [StringLength(2000)]
    [Required]
    public string? Title { get; init; }

    [JsonPropertyName("hostelName")]
    [Display(Name = "Hostel / house")]
    [StringLength(2000)]
    public string? HostelName { get; init; }

    [JsonPropertyName("publishDate")]
    [Display(Name = "Publish date")]
    public DateTimeOffset? PublishDate { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Details")]
    [StringLength(2000)]
    public string? Description { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}