// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the Organization profile screen.</summary>
public sealed class ScreenSetupOrganizationProfileModel : ErpScreenModel
{
    [JsonPropertyName("trustName")]
    [Display(Name = "Organization / trust name")]
    [StringLength(2000)]
    [Required]
    public string? TrustName { get; init; }

    [JsonPropertyName("registrationNumber")]
    [Display(Name = "Registration / trust number")]
    [StringLength(2000)]
    public string? RegistrationNumber { get; init; }

    [JsonPropertyName("headOfficeEmail")]
    [Display(Name = "Head office email")]
    [StringLength(2000)]
    [Required]
    public string? HeadOfficeEmail { get; init; }

    [JsonPropertyName("headOfficePhone")]
    [Display(Name = "Head office contact phone")]
    [StringLength(2000)]
    public string? HeadOfficePhone { get; init; }

    [JsonPropertyName("headOfficeAddress")]
    [Display(Name = "Head office full address")]
    [StringLength(2000)]
    public string? HeadOfficeAddress { get; init; }

    [JsonPropertyName("organizationLogo")]
    [Display(Name = "Organization logo (PNG/SVG)")]
    [StringLength(2000)]
    public string? OrganizationLogo { get; init; }

    [JsonPropertyName("websiteUrl")]
    [Display(Name = "Website URL")]
    [StringLength(2000)]
    public string? WebsiteUrl { get; init; }

    [JsonPropertyName("multiBranchMode")]
    [Display(Name = "Multi-branch mode")]
    public bool? MultiBranchMode { get; init; }

}