using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using vrsss.Api.Common.Models;
using vrsss.Api.Interfaces.Security;

namespace vrsss.Api.Security;

public class TokenService : ITokenService
{
    private readonly JwtSettings _settings;

    public TokenService(JwtSettings settings)
    {
        _settings = settings;
    }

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
            Expires = DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes),
            SigningCredentials = new SigningCredentials(_settings.SigningKey, SecurityAlgorithms.HmacSha256)
        });
        return new AccessToken(token, _settings.ExpiryMinutes * 60);
    }

    public AccessToken CreateCandidateToken(int candidateId)
    {
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = JwtSettings.Issuer,
            Claims = new Dictionary<string, object> { ["cid"] = candidateId.ToString() },
            Expires = DateTime.UtcNow.AddHours(_settings.CandidateExpiryHours),
            SigningCredentials = new SigningCredentials(_settings.SigningKey, SecurityAlgorithms.HmacSha256)
        });
        return new AccessToken(token, _settings.CandidateExpiryHours * 60 * 60);
    }

    public RefreshToken CreateRefreshToken()
    {
        var value = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
        return new RefreshToken(value, HashRefreshToken(value), DateTimeOffset.UtcNow.AddDays(_settings.RefreshDays));
    }

    public string HashRefreshToken(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
