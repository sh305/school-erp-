// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Parent–teacher communication screen.</summary>
public sealed class ScreenParentMessagesModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("parentName")]
    [Display(Name = "Parent / guardian")]
    [StringLength(2000)]
    public string? ParentName { get; init; }

    [JsonPropertyName("subject")]
    [Display(Name = "Subject")]
    [StringLength(2000)]
    public string? Subject { get; init; }

    [JsonPropertyName("message")]
    [Display(Name = "Message")]
    [StringLength(2000)]
    public string? Message { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}