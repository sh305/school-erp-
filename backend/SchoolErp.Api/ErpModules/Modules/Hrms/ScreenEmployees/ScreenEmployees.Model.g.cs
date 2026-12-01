// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Employee records screen.</summary>
public sealed class ScreenEmployeesModel : ErpScreenModel
{
    [JsonPropertyName("employeeId")]
    [Display(Name = "Employee ID")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeId { get; init; }

    [JsonPropertyName("fullName")]
    [Display(Name = "Employee name")]
    [StringLength(2000)]
    [Required]
    public string? FullName { get; init; }

    [JsonPropertyName("designation")]
    [Display(Name = "Designation")]
    [StringLength(2000)]
    public string? Designation { get; init; }

    [JsonPropertyName("department")]
    [Display(Name = "Department")]
    [StringLength(2000)]
    public string? Department { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}