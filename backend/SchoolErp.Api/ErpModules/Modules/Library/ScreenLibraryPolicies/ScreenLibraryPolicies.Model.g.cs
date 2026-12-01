// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Issue & return policies screen.</summary>
public sealed class ScreenLibraryPoliciesModel : ErpScreenModel
{
    [JsonPropertyName("policyName")]
    [Display(Name = "Policy name")]
    [StringLength(2000)]
    [Required]
    public string? PolicyName { get; init; }

    [JsonPropertyName("memberType")]
    [Display(Name = "Member type")]
    [StringLength(2000)]
    public string? MemberType { get; init; }

    [JsonPropertyName("maxBooks")]
    [Display(Name = "Maximum books")]
    public decimal? MaxBooks { get; init; }

    [JsonPropertyName("loanDays")]
    [Display(Name = "Loan period (days)")]
    public decimal? LoanDays { get; init; }

    [JsonPropertyName("renewalsAllowed")]
    [Display(Name = "Renewals allowed")]
    public decimal? RenewalsAllowed { get; init; }

}