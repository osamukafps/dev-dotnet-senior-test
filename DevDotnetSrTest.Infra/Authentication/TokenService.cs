using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace DevDotnetSrTest.Infra.Authentication;

public sealed class TokenService(IOptions<JwtOptions> options) : ITokenService
{
    private const int MinimumKeyLength = 32;
    private readonly JwtOptions _options = options.Value;

    public TokenResponse GenerateToken(string email)
    {
        ValidateOptions();

        var expiresAtUtc = DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes);
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, email),
            new Claim(JwtRegisteredClaimNames.Name, email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        var tokenValue = new JwtSecurityTokenHandler().WriteToken(token);

        return new TokenResponse(tokenValue, expiresAtUtc);
    }

    public bool IsValidUser(string email, string password)
    {
        return string.Equals(email, LoginCredentials.Email, StringComparison.OrdinalIgnoreCase)
            && password == LoginCredentials.Password;
    }

    private void ValidateOptions()
    {
        if (string.IsNullOrWhiteSpace(_options.Issuer))
        {
            throw new InvalidOperationException("JWT issuer is not configured.");
        }

        if (string.IsNullOrWhiteSpace(_options.Audience))
        {
            throw new InvalidOperationException("JWT audience is not configured.");
        }

        if (string.IsNullOrWhiteSpace(_options.Key))
        {
            throw new InvalidOperationException("JWT key is not configured. Set the Jwt__Key environment variable.");
        }

        if (_options.Key.Length < MinimumKeyLength)
        {
            throw new InvalidOperationException("JWT key must have at least 32 characters.");
        }

        if (_options.ExpiryMinutes <= 0)
        {
            throw new InvalidOperationException("JWT expiry minutes must be greater than zero.");
        }
    }
}
