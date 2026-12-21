using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using vrsss.Application.Interfaces.External;
using vrsss.Domain.Entities;

namespace vrsss.Infrastructure.Services;

public class TokenService(JwtSettings settings) : ITokenService
{
    /// <summary>The token only identifies the user; access is read from the database on every request.</summary>
    public AccessToken Create(User user)
    {
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = JwtSettings.Issuer,
            Claims = new Dictionary<string, object> { [JwtRegisteredClaimNames.Sub] = user.Id.ToString() },
            Expires = DateTime.UtcNow.AddMinutes(settings.ExpiryMinutes),
            SigningCredentials = new SigningCredentials(settings.SigningKey, SecurityAlgorithms.HmacSha256)
        });
        return new AccessToken(token, settings.ExpiryMinutes * 60);
    }
}
