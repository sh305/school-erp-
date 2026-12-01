// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Enquiry inbox screen.</summary>
public sealed class ScreenEnquiryInboxModel : ErpScreenModel
{
    [JsonPropertyName("parentName")]
    [Display(Name = "Parent / guardian")]
    [StringLength(2000)]
    [Required]
    public string? ParentName { get; init; }

    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("email")]
    [Display(Name = "Email")]
    [StringLength(2000)]
    public string? Email { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Grade applying for")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}