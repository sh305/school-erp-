// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Departments & designations screen.</summary>
public sealed class ScreenDepartmentsDesignationsModel : ErpScreenModel
{
    [JsonPropertyName("name")]
    [Display(Name = "Name")]
    [StringLength(2000)]
    [Required]
    public string? Name { get; init; }

    [JsonPropertyName("type")]
    [Display(Name = "Department or designation")]
    [StringLength(2000)]
    public string? Type { get; init; }

    [JsonPropertyName("manager")]
    [Display(Name = "Manager")]
    [StringLength(2000)]
    public string? Manager { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}