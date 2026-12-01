// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Create teacher screen.</summary>
public sealed class ScreenCreateTeacherModel : ErpScreenModel
{
    [JsonPropertyName("employeeId")]
    [Display(Name = "Teacher ID")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeId { get; init; }

    [JsonPropertyName("fullName")]
    [Display(Name = "Teacher name")]
    [StringLength(2000)]
    [Required]
    public string? FullName { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}