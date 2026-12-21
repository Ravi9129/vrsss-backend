using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using vrsss.Application.Interfaces.External;

namespace vrsss.Infrastructure.Services;

public class TokenService(JwtSettings settings) : ITokenService
{
    /// <summary>The token only names the user and the session; access is read from the database.</summary>
    public AccessToken CreateAccessToken(int userId, int sessionId)
    {
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = JwtSettings.Issuer,
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = userId.ToString(),
                [JwtRegisteredClaimNames.Sid] = sessionId.ToString()
            },
            Expires = DateTime.UtcNow.AddMinutes(settings.ExpiryMinutes),
            SigningCredentials = new SigningCredentials(settings.SigningKey, SecurityAlgorithms.HmacSha256)
        });
        return new AccessToken(token, settings.ExpiryMinutes * 60);
    }

    public RefreshToken CreateRefreshToken()
    {
        var value = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
        return new RefreshToken(value, HashRefreshToken(value), DateTimeOffset.UtcNow.AddDays(settings.RefreshDays));
    }

    public string HashRefreshToken(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
