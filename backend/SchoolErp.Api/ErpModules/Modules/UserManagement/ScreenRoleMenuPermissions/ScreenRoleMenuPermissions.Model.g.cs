// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Menu permissions screen.</summary>
public sealed class ScreenRoleMenuPermissionsModel : ErpScreenModel
{
    [JsonPropertyName("userId")]
    [Display(Name = "User ID")]
    [StringLength(2000)]
    public string? UserId { get; init; }

    [JsonPropertyName("username")]
    [Display(Name = "Username")]
    [StringLength(2000)]
    public string? Username { get; init; }

    [JsonPropertyName("userDisplayName")]
    [Display(Name = "User display name")]
    [StringLength(2000)]
    public string? UserDisplayName { get; init; }

    [JsonPropertyName("userRole")]
    [Display(Name = "User role")]
    [StringLength(2000)]
    public string? UserRole { get; init; }

    [JsonPropertyName("roleCode")]
    [Display(Name = "Role code")]
    [StringLength(2000)]
    public string? RoleCode { get; init; }

    [JsonPropertyName("roleName")]
    [Display(Name = "Role name")]
    [StringLength(2000)]
    public string? RoleName { get; init; }

    [JsonPropertyName("permissionKey")]
    [Display(Name = "Permission key")]
    [StringLength(2000)]
    public string? PermissionKey { get; init; }

    [JsonPropertyName("menuId")]
    [Display(Name = "Menu ID")]
    [StringLength(2000)]
    public string? MenuId { get; init; }

    [JsonPropertyName("moduleId")]
    [Display(Name = "Module ID")]
    [StringLength(2000)]
    public string? ModuleId { get; init; }

    [JsonPropertyName("menuName")]
    [Display(Name = "Menu name")]
    [StringLength(2000)]
    [Required]
    public string? MenuName { get; init; }

    [JsonPropertyName("moduleName")]
    [Display(Name = "Module")]
    [StringLength(2000)]
    public string? ModuleName { get; init; }

    [JsonPropertyName("canView")]
    [Display(Name = "View")]
    [StringLength(2000)]
    public string? CanView { get; init; }

    [JsonPropertyName("canCreate")]
    [Display(Name = "Create")]
    [StringLength(2000)]
    public string? CanCreate { get; init; }

    [JsonPropertyName("canEdit")]
    [Display(Name = "Edit")]
    [StringLength(2000)]
    public string? CanEdit { get; init; }

    [JsonPropertyName("canDelete")]
    [Display(Name = "Delete")]
    [StringLength(2000)]
    public string? CanDelete { get; init; }

    [JsonPropertyName("canExport")]
    [Display(Name = "Export")]
    [StringLength(2000)]
    public string? CanExport { get; init; }

    [JsonPropertyName("canApprove")]
    [Display(Name = "Approve")]
    [StringLength(2000)]
    public string? CanApprove { get; init; }

}