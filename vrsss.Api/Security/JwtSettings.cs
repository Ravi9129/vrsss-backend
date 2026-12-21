using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace vrsss.Api.Security;

public class JwtSettings
{
    public const string Issuer = "vrsss-api";

    public JwtSettings(IConfiguration configuration)
    {
        var key = configuration["Jwt:Key"] ?? "";
        if (key.Length < 32)
        {
            throw new InvalidOperationException("Set Jwt:Key to a secret of at least 32 characters.");
        }
        SigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        ExpiryMinutes = configuration.GetValue("Jwt:ExpiryMinutes", 15);
        RefreshDays = configuration.GetValue("Jwt:RefreshDays", 7);
        CandidateExpiryHours = configuration.GetValue("Jwt:CandidateExpiryHours", 12);
    }

    public SymmetricSecurityKey SigningKey { get; }
    public int ExpiryMinutes { get; }
    public int RefreshDays { get; }

    /// <summary>Candidates sign in again after this many hours.</summary>
    public int CandidateExpiryHours { get; }
}
