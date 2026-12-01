// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Rules & overdue fines screen.</summary>
public sealed class ScreenLibraryPoliciesModel : ErpScreenModel
{
    [JsonPropertyName("policyName")]
    [Display(Name = "Rule / fine name")]
    [StringLength(2000)]
    [Required]
    public string? PolicyName { get; init; }

    [JsonPropertyName("memberType")]
    [Display(Name = "Member type")]
    [StringLength(2000)]
    public string? MemberType { get; init; }

    [JsonPropertyName("maxBooks")]
    [Display(Name = "Max books allowed")]
    public decimal? MaxBooks { get; init; }

    [JsonPropertyName("loanDays")]
    [Display(Name = "Loan days")]
    public decimal? LoanDays { get; init; }

    [JsonPropertyName("dailyRate")]
    [Display(Name = "Late fine per day")]
    public decimal? DailyRate { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}