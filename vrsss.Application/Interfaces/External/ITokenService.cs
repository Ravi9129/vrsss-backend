using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.External;

public record AccessToken(string Value, int ExpiresInSeconds);

public interface ITokenService
{
    AccessToken Create(User user);
}
