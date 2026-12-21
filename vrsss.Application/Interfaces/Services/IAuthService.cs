using vrsss.Application.DTOs.Auth;

namespace vrsss.Application.Interfaces.Services;

public interface IAuthService
{
    Task<LoginResultDto> LoginAsync(LoginDto dto, CancellationToken ct);
}
