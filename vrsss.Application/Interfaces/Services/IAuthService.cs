using vrsss.Application.DTOs;

namespace vrsss.Application.Interfaces.Services;

public interface IAuthService
{
    Task<LoginResultDto> LoginAsync(LoginDto dto, CancellationToken ct);
}
