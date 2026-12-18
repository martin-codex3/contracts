using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using backend.Models;
using backend.Models.Organisations;
using Microsoft.Extensions.Options;

namespace backend.Services;

public class TokenService(IOptions<JwtSettings> jwtSettings)
{
    private readonly JwtSettings _settings = jwtSettings.Value; // this stores the jwtsettinmgs

    // the method to create the jwt token
    public (string Token, DateTime ExpiresAt) CreateToken(
        ApplicationUser applicationUser,
        Organisation organisation,
        IEnumerable<string> roles
    )
    {
        var expiresAt = DateTime.Now.AddMinutes(-_settings.ExpiryMinutes);

        // we will create the token claims here
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, applicationUser.Id),
            new(JwtRegisteredClaimNames.Email, applicationUser.Email!),
            new(
                JwtRegisteredClaimNames.Name,
                $"{applicationUser.FirstName} {applicationUser.LastName}"
            ),
            new("tenant_id", organisation.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        // we will add one role
        claims.AddRange(roles.Select(role => new Claim("role", role)));

        // we will generate the actual token
    }
}
