// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Employee documents screen.</summary>
public sealed class ScreenEmployeeDocumentsModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("documentType")]
    [Display(Name = "Document type")]
    [StringLength(2000)]
    public string? DocumentType { get; init; }

    [JsonPropertyName("documentNumber")]
    [Display(Name = "Document number")]
    [StringLength(2000)]
    public string? DocumentNumber { get; init; }

    [JsonPropertyName("expiryDate")]
    [Display(Name = "Expiry date")]
    public DateTimeOffset? ExpiryDate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}