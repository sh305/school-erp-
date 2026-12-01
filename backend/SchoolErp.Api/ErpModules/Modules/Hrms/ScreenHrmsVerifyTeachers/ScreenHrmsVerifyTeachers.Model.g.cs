// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Verify teachers screen.</summary>
public sealed class ScreenHrmsVerifyTeachersModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Teacher name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email ID")]
    [StringLength(2000)]
    public string? Email { get; init; }

    [JsonPropertyName("idProofType")]
    [Display(Name = "ID proof type")]
    [StringLength(2000)]
    public string? IdProofType { get; init; }

    [JsonPropertyName("idProofNumber")]
    [Display(Name = "ID proof number")]
    [StringLength(2000)]
    public string? IdProofNumber { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}