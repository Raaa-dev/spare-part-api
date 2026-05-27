using KB.SPMS.Service.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace KB.SPMS.Service.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddExternalIdentityAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(ExternalIdentityOptions.SectionName);
        var options = section.Get<ExternalIdentityOptions>() ?? new ExternalIdentityOptions();

        services.Configure<ExternalIdentityOptions>(section);

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(jwtOptions =>
            {
                if (!string.IsNullOrWhiteSpace(options.Authority))
                {
                    jwtOptions.Authority = options.Authority;
                }

                if (!string.IsNullOrWhiteSpace(options.MetadataAddress))
                {
                    jwtOptions.MetadataAddress = options.MetadataAddress;
                }

                if (!string.IsNullOrWhiteSpace(options.Audience))
                {
                    jwtOptions.Audience = options.Audience;
                }

                jwtOptions.RequireHttpsMetadata = options.RequireHttpsMetadata;
                jwtOptions.MapInboundClaims = false;
                jwtOptions.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = options.ValidateIssuer,
                    ValidateAudience = options.ValidateAudience,
                    ValidateLifetime = options.ValidateLifetime,
                    NameClaimType = options.NameClaimType,
                    RoleClaimType = options.RoleClaimType,
                    ClockSkew = TimeSpan.FromMinutes(options.ClockSkewMinutes)
                };
            });

        return services;
    }
}
