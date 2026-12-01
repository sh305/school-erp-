// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Staff diary screen.</summary>
public sealed class ScreenStaffDiaryModel : ErpScreenModel
{
    [JsonPropertyName("employeeName")]
    [Display(Name = "Staff member")]
    [StringLength(2000)]
    [Required]
    public string? EmployeeName { get; init; }

    [JsonPropertyName("date")]
    [Display(Name = "Date")]
    public DateTimeOffset? Date { get; init; }

    [JsonPropertyName("title")]
    [Display(Name = "Entry title")]
    [StringLength(2000)]
    public string? Title { get; init; }

    [JsonPropertyName("description")]
    [Display(Name = "Notes")]
    [StringLength(2000)]
    public string? Description { get; init; }

}