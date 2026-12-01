// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Branch access & switch screen.</summary>
public sealed class ScreenSetupBranchAccessModel : ErpScreenModel
{
    [JsonPropertyName("staffUser")]
    [Display(Name = "Select staff / admin user")]
    [StringLength(2000)]
    public string? StaffUser { get; init; }

    [JsonPropertyName("primaryBranch")]
    [Display(Name = "Primary / default branch")]
    [StringLength(2000)]
    public string? PrimaryBranch { get; init; }

    [JsonPropertyName("additionalBranches")]
    [Display(Name = "Additional allowed branches")]
    [StringLength(2000)]
    public string? AdditionalBranches { get; init; }

    [JsonPropertyName("crossBranchView")]
    [Display(Name = "Cross-branch consolidated view")]
    public bool? CrossBranchView { get; init; }

    [JsonPropertyName("studentTransfer")]
    [Display(Name = "Allow inter-branch student transfer")]
    public bool? StudentTransfer { get; init; }

    [JsonPropertyName("dataIsolation")]
    [Display(Name = "Data isolation level")]
    [StringLength(2000)]
    public string? DataIsolation { get; init; }

}