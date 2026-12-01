// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Branch / campus master screen.</summary>
public sealed class ScreenSetupBranchMasterModel : ErpScreenModel
{
    [JsonPropertyName("branchName")]
    [Display(Name = "Branch / school name")]
    [StringLength(2000)]
    [Required]
    public string? BranchName { get; init; }

    [JsonPropertyName("branchCode")]
    [Display(Name = "Branch code (unique)")]
    [StringLength(2000)]
    [Required]
    public string? BranchCode { get; init; }

    [JsonPropertyName("board")]
    [Display(Name = "Education board affiliation")]
    [StringLength(2000)]
    public string? Board { get; init; }

    [JsonPropertyName("affiliationNumber")]
    [Display(Name = "Affiliation / UDISE number")]
    [StringLength(2000)]
    public string? AffiliationNumber { get; init; }

    [JsonPropertyName("principalName")]
    [Display(Name = "Branch principal name")]
    [StringLength(2000)]
    public string? PrincipalName { get; init; }

    [JsonPropertyName("principalSignature")]
    [Display(Name = "Principal digital signature")]
    [StringLength(2000)]
    public string? PrincipalSignature { get; init; }

    [JsonPropertyName("branchAddress")]
    [Display(Name = "Branch address & city")]
    [StringLength(2000)]
    public string? BranchAddress { get; init; }

    [JsonPropertyName("branchStatus")]
    [Display(Name = "Branch status")]
    public bool? BranchStatus { get; init; }

}