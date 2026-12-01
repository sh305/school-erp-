// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Branch Access Map screen.</summary>
public sealed class ScreenUserBranchAccessModel : ErpScreenModel
{
    [JsonPropertyName("userName")]
    [Display(Name = "Select user")]
    [StringLength(2000)]
    [Required]
    public string? UserName { get; init; }

    [JsonPropertyName("accessMode")]
    [Display(Name = "Branch access mode")]
    [StringLength(2000)]
    public string? AccessMode { get; init; }

    [JsonPropertyName("allowedBranches")]
    [Display(Name = "Allowed branches")]
    [StringLength(2000)]
    public string? AllowedBranches { get; init; }

    [JsonPropertyName("branchRoles")]
    [Display(Name = "Branch-specific roles (Branch = Role)")]
    [StringLength(2000)]
    public string? BranchRoles { get; init; }

    [JsonPropertyName("canViewConsolidated")]
    [Display(Name = "Allow combined reports")]
    public bool? CanViewConsolidated { get; init; }

    [JsonPropertyName("allowStudentTransfer")]
    [Display(Name = "Allow inter-branch student transfer")]
    public bool? AllowStudentTransfer { get; init; }

}