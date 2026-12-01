// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Role Master screen.</summary>
public sealed class ScreenRolesPermissionsModel : ErpScreenModel
{
    [JsonPropertyName("roleName")]
    [Display(Name = "Role name")]
    [StringLength(2000)]
    [Required]
    public string? RoleName { get; init; }

    [JsonPropertyName("roleCode")]
    [Display(Name = "Role code")]
    [StringLength(2000)]
    [Required]
    public string? RoleCode { get; init; }

    [JsonPropertyName("hierarchyLevel")]
    [Display(Name = "Hierarchy level")]
    [StringLength(2000)]
    public string? HierarchyLevel { get; init; }

    [JsonPropertyName("dataScope")]
    [Display(Name = "Data visibility scope")]
    [StringLength(2000)]
    public string? DataScope { get; init; }

    [JsonPropertyName("applicableTo")]
    [Display(Name = "Applicable to")]
    [StringLength(2000)]
    public string? ApplicableTo { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Role description")]
    [StringLength(2000)]
    public string? Description { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Role status")]
    [StringLength(2000)]
    public string? Status { get; init; }

    [JsonPropertyName("isSystemRole")]
    [Display(Name = "System role (locked)")]
    public bool? IsSystemRole { get; init; }

}