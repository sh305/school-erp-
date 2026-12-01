// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Staff & teachers screen.</summary>
public sealed class ScreenEmployeesModel : ErpScreenModel
{
    [JsonPropertyName("employeeId")]
    [Display(Name = "Staff ID")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeId { get; init; }

    [JsonPropertyName("fullName")]
    [Display(Name = "Full name")]
    [StringLength(2000)]
    [Required]
    public string? FullName { get; init; }

    [JsonPropertyName("designation")]
    [Display(Name = "Role / designation")]
    [StringLength(2000)]
    public string? Designation { get; init; }

    [JsonPropertyName("department")]
    [Display(Name = "Department")]
    [StringLength(2000)]
    public string? Department { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone number")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

    [JsonPropertyName("branch")]
    [Display(Name = "Branch / campus")]
    [StringLength(2000)]
    public string? Branch { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}