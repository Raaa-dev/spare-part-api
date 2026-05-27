namespace KB.SPMS.Service.Security;

public sealed class ExternalIdentityOptions
{
    public const string SectionName = "ExternalIdentity";

    public string? Authority { get; set; }

    public string? MetadataAddress { get; set; }

    public string? Audience { get; set; }

    public string NameClaimType { get; set; } = "name";

    public string RoleClaimType { get; set; } = "roles";

    public bool RequireHttpsMetadata { get; set; } = true;

    public bool ValidateIssuer { get; set; } = true;

    public bool ValidateAudience { get; set; } = true;

    public bool ValidateLifetime { get; set; } = true;

    public int ClockSkewMinutes { get; set; } = 5;
}
