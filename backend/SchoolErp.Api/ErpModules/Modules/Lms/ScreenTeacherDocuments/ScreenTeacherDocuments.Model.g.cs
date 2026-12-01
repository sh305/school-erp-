// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Teacher documents screen.</summary>
public sealed class ScreenTeacherDocumentsModel : ErpScreenModel
{
    [JsonPropertyName("teacher")]
    [Display(Name = "Teacher")]
    [StringLength(2000)]
    [Required]
    public string? Teacher { get; init; }

    [JsonPropertyName("documentType")]
    [Display(Name = "Document type")]
    [StringLength(2000)]
    public string? DocumentType { get; init; }

    [JsonPropertyName("documentName")]
    [Display(Name = "Document name")]
    [StringLength(2000)]
    public string? DocumentName { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Upload date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}