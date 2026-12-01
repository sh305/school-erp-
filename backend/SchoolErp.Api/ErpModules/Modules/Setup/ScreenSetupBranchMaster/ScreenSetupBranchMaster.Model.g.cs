// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Branches / campuses screen.</summary>
public sealed class ScreenSetupBranchMasterModel : ErpScreenModel
{
    [JsonPropertyName("branchName")]
    [Display(Name = "Branch / campus name")]
    [StringLength(2000)]
    [Required]
    public string? BranchName { get; init; }

    [JsonPropertyName("branchCode")]
    [Display(Name = "Branch code (e.g. MAIN-01)")]
    [StringLength(2000)]
    [Required]
    public string? BranchCode { get; init; }

    [JsonPropertyName("board")]
    [Display(Name = "Education board")]
    [StringLength(2000)]
    public string? Board { get; init; }

    [JsonPropertyName("affiliationNumber")]
    [Display(Name = "Affiliation / UDISE no.")]
    [StringLength(2000)]
    public string? AffiliationNumber { get; init; }

    [JsonPropertyName("principalName")]
    [Display(Name = "Branch principal name")]
    [StringLength(2000)]
    public string? PrincipalName { get; init; }

    [JsonPropertyName("branchAddress")]
    [Display(Name = "Branch address & city")]
    [StringLength(2000)]
    public string? BranchAddress { get; init; }

    [JsonPropertyName("branchStatus")]
    [Display(Name = "Active branch")]
    public bool? BranchStatus { get; init; }

}