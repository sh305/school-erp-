// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Staff & teachers screen.</summary>
public sealed class ScreenEmployeesModel : ErpScreenModel
{
    [JsonPropertyName("fullName")]
    [Display(Name = "Name")]
    [StringLength(2000)]
    [Required]
    public string? FullName { get; init; }

    [JsonPropertyName("fatherName")]
    [Display(Name = "Father name")]
    [StringLength(2000)]
    [Required]
    public string? FatherName { get; init; }

    [JsonPropertyName("motherName")]
    [Display(Name = "Mother name")]
    [StringLength(2000)]
    [Required]
    public string? MotherName { get; init; }

    [JsonPropertyName("gender")]
    [Display(Name = "Gender")]
    [StringLength(2000)]
    public string? Gender { get; init; }

    [JsonPropertyName("address")]
    [Display(Name = "Address")]
    [StringLength(2000)]
    public string? Address { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email ID")]
    [StringLength(2000)]
    [Required]
    public string? Email { get; init; }

    [JsonPropertyName("idProofType")]
    [Display(Name = "Select ID proof")]
    [StringLength(2000)]
    public string? IdProofType { get; init; }

    [JsonPropertyName("idProofNumber")]
    [Display(Name = "ID proof number")]
    [StringLength(2000)]
    public string? IdProofNumber { get; init; }

    [JsonPropertyName("branch")]
    [Display(Name = "Branch / campus")]
    [StringLength(2000)]
    public string? Branch { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Verification status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}