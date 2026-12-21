using vrsss.Api.DTOs.Auth;

namespace vrsss.Api.Interfaces.Services;

public interface IAuthService
{
    Task<LoginResultDto> LoginAsync(LoginDto dto, CancellationToken ct);
}
