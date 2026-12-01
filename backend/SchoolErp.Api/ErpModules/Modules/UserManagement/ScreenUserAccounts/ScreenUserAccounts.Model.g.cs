// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the User Management screen.</summary>
public sealed class ScreenUserAccountsModel : ErpScreenModel
{
    [JsonPropertyName("fullName")]
    [Display(Name = "Staff / user name")]
    [StringLength(2000)]
    [Required]
    public string? FullName { get; init; }

    [JsonPropertyName("userType")]
    [Display(Name = "User type")]
    [StringLength(2000)]
    public string? UserType { get; init; }

    [JsonPropertyName("staffProfile")]
    [Display(Name = "Link staff profile")]
    [StringLength(2000)]
    public string? StaffProfile { get; init; }

    [JsonPropertyName("username")]
    [Display(Name = "Login email / username")]
    [StringLength(2000)]
    [Required]
    public string? Username { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Login email")]
    [StringLength(2000)]
    [Required]
    public string? Email { get; init; }

    [JsonPropertyName("mobile")]
    [Display(Name = "Mobile number (2FA / OTP)")]
    [StringLength(2000)]
    [Required]
    public string? Mobile { get; init; }

    [JsonPropertyName("role")]
    [Display(Name = "Primary role")]
    [StringLength(2000)]
    [Required]
    public string? Role { get; init; }

    [JsonPropertyName("defaultBranch")]
    [Display(Name = "Default home branch")]
    [StringLength(2000)]
    public string? DefaultBranch { get; init; }

    [JsonPropertyName("passwordSetupMode")]
    [Display(Name = "Password setup mode")]
    [StringLength(2000)]
    public string? PasswordSetupMode { get; init; }

    [JsonPropertyName("forcePasswordReset")]
    [Display(Name = "Force password reset")]
    [StringLength(2000)]
    public string? ForcePasswordReset { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Account status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}