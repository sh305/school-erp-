// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Library members screen.</summary>
public sealed class ScreenLibraryMembersModel : ErpScreenModel
{
    [JsonPropertyName("memberId")]
    [Display(Name = "Member ID")]
    [StringLength(2000)]
    [Required]
    public string? MemberId { get; init; }

    [JsonPropertyName("fullName")]
    [Display(Name = "Member name")]
    [StringLength(2000)]
    [Required]
    public string? FullName { get; init; }

    [JsonPropertyName("memberType")]
    [Display(Name = "Student or staff")]
    [StringLength(2000)]
    public string? MemberType { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Class / grade")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("phone")]
    [Display(Name = "Phone")]
    [StringLength(2000)]
    public string? Phone { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}