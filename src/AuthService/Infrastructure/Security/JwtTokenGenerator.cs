using AuthService.Configurations;
using AuthService.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthService.Infrastructure.Security;

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly JwtSettings _jwtSettings;

    public JwtTokenGenerator(IOptions<JwtSettings> jwtOptions)
    {
        _jwtSettings = jwtOptions.Value;
    }

    public string GenerateAccessToken(User user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub,user.Id.ToString()),

            new(JwtRegisteredClaimNames.Email,user.Email),

            new(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),

            new(ClaimTypes.NameIdentifier,user.Id.ToString())
        };

        if (string.IsNullOrWhiteSpace(_jwtSettings.Key))
        {
            throw new InvalidOperationException("JWT key is missing. Configure Jwt:Key or JwtSettings:Key in user secrets.");
        }

        byte[] keyBytes;

        try
        {
            keyBytes = Convert.FromBase64String(_jwtSettings.Key);
        }
        catch (FormatException)
        {
            keyBytes = Encoding.UTF8.GetBytes(_jwtSettings.Key);
        }

        var securityKey = new SymmetricSecurityKey(keyBytes);

        var credentials =
            new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

        var expiresAtUtc = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}