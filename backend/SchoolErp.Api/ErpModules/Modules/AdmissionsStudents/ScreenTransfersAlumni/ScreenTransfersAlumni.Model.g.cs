// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Transfers & TC screen.</summary>
public sealed class ScreenTransfersAlumniModel : ErpScreenModel
{
    [JsonPropertyName("studentName")]
    [Display(Name = "Student name")]
    [StringLength(2000)]
    [Required]
    public string? StudentName { get; init; }

    [JsonPropertyName("grade")]
    [Display(Name = "Last class")]
    [StringLength(2000)]
    public string? Grade { get; init; }

    [JsonPropertyName("leavingDate")]
    [Display(Name = "Leaving date")]
    public DateTimeOffset? LeavingDate { get; init; }

    [JsonPropertyName("destination")]
    [Display(Name = "New school / reason")]
    [StringLength(2000)]
    public string? Destination { get; init; }

    [JsonPropertyName("branch")]
    [Display(Name = "Branch / campus")]
    [StringLength(2000)]
    public string? Branch { get; init; }

    [JsonPropertyName("status")]
    [Display(Name = "Status")]
    [StringLength(2000)]
    public string? Status { get; init; }

}