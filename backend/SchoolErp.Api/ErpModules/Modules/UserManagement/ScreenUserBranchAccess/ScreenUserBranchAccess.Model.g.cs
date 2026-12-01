// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Branch access screen.</summary>
public sealed class ScreenUserBranchAccessModel : ErpScreenModel
{
    [JsonPropertyName("userName")]
    [Display(Name = "Staff user")]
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

    [JsonPropertyName("canViewConsolidated")]
    [Display(Name = "Allow all-branch summary")]
    public bool? CanViewConsolidated { get; init; }

    [JsonPropertyName("allowStudentTransfer")]
    [Display(Name = "Allow inter-branch student transfer")]
    public bool? AllowStudentTransfer { get; init; }

}