// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Staff user accounts screen.</summary>
public sealed class ScreenUserAccountsModel : ErpScreenModel
{
    [JsonPropertyName("fullName")]
    [Display(Name = "Staff full name")]
    [StringLength(2000)]
    [Required]
    public string? FullName { get; init; }

    [JsonPropertyName("username")]
    [Display(Name = "Login username")]
    [StringLength(2000)]
    [Required]
    public string? Username { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

    [JsonPropertyName("mobile")]
    [Display(Name = "Phone number")]
    [StringLength(2000)]
    public string? Mobile { get; init; }

    [JsonPropertyName("role")]
    [Display(Name = "Primary role")]
    [StringLength(2000)]
    [Required]
    public string? Role { get; init; }

    [JsonPropertyName("defaultBranch")]
    [Display(Name = "Home branch")]
    [StringLength(2000)]
    public string? DefaultBranch { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Account status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}