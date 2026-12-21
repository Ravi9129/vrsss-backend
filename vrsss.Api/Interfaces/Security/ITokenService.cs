using vrsss.Api.Common.Models;

namespace vrsss.Api.Interfaces.Security;

public interface ITokenService
{
    /// <summary>Short-lived token sent with every request.</summary>
    AccessToken CreateAccessToken(int userId, int sessionId);

    /// <summary>Random long-lived token used once to get the next pair.</summary>
    RefreshToken CreateRefreshToken();

    /// <summary>Token of a candidate on the website. It has no session, so it only opens candidate endpoints.</summary>
    AccessToken CreateCandidateToken(int candidateId);
    string HashRefreshToken(string value);
}
