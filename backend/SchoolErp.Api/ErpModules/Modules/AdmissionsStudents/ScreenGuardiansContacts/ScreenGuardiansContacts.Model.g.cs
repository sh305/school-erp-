// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Parents & guardians screen.</summary>
public sealed class ScreenGuardiansContactsModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("guardianName")]
    [Display(Name = "Parent / guardian name")]
    [StringLength(2000)]
    [Required]
    public string? GuardianName { get; init; }

    [JsonPropertyName("relationship")]
    [Display(Name = "Relationship")]
    [StringLength(2000)]
    public string? Relationship { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone number")]
    [StringLength(2000)]
    [Required]
    public string? Phone { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

}