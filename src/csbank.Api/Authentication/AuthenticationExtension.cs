using System.Text;
using CSBank.Application.Models.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace CSBank.Api.Authentication;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var jwtSection = configuration.GetSection("Jwt");
        var jwtOptions = jwtSection.Get<JwtOptions>();

        if (jwtOptions is null || Encoding.UTF8.GetByteCount(jwtOptions.Secret) < 32 ||
            string.IsNullOrWhiteSpace(jwtOptions.Issuer) || string.IsNullOrWhiteSpace(jwtOptions.Audience) ||
            jwtOptions.ExpiryInMinutes <= 0)
            throw new InvalidOperationException("Configure Jwt issuer, audience, positive expiry and a signing secret of at least 32 bytes.");

        services.AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme
        ).AddJwtBearer(
            options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = true,
                    ValidAudience = jwtOptions!.Audience,

                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions!.Issuer,

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtOptions.Secret)
                    )
                };
            }
        );

        services.AddAuthorizationBuilder().SetDefaultPolicy(
            new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .RequireAssertion(context => Guid.TryParse(
                    context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                    out var id) && id != Guid.Empty)
                .Build());

        return services;
    }
}
