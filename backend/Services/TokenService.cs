using System.Security.Claims;
using System.Text;
using backend.Models;
using backend.Models.Organisations;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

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
        var expiresAt = DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes);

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
        SymmetricSecurityKey signingKey = new(Encoding.UTF8.GetBytes(_settings.Key!));
        SigningCredentials credentials = new(signingKey, SecurityAlgorithms.HmacSha256);

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            Audience = _settings.Audience,
            Issuer = _settings.Issuer,
            SigningCredentials = credentials,
        };

        var handler = new JsonWebTokenHandler();
        var token = handler.CreateToken(descriptor);

        return (token, expiresAt);
    }
}
