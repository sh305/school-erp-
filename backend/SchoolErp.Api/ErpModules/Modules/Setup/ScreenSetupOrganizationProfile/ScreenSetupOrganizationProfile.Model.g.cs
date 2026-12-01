// Generated from src/erpModules.js by npm run generate:erp-contracts.
#nullable enable
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

/// <summary>Typed fields for the School profile screen.</summary>
public sealed class ScreenSetupOrganizationProfileModel : ErpScreenModel
{
    [JsonPropertyName("trustName")]
    [Display(Name = "School / organization name")]
    [StringLength(2000)]
    [Required]
    public string? TrustName { get; init; }

    [JsonPropertyName("registrationNumber")]
    [Display(Name = "Registration / trust no.")]
    [StringLength(2000)]
    public string? RegistrationNumber { get; init; }

    [JsonPropertyName("headOfficeEmail")]
    [Display(Name = "School email")]
    [StringLength(2000)]
    [Required]
    public string? HeadOfficeEmail { get; init; }

    [JsonPropertyName("headOfficePhone")]
    [Display(Name = "Contact phone")]
    [StringLength(2000)]
    public string? HeadOfficePhone { get; init; }

    [JsonPropertyName("headOfficeAddress")]
    [Display(Name = "School address")]
    [StringLength(2000)]
    public string? HeadOfficeAddress { get; init; }

    [JsonPropertyName("organizationLogo")]
    [Display(Name = "School logo (PNG/JPG)")]
    [StringLength(2000)]
    public string? OrganizationLogo { get; init; }

    [JsonPropertyName("websiteUrl")]
    [Display(Name = "Website URL")]
    [StringLength(2000)]
    public string? WebsiteUrl { get; init; }

}