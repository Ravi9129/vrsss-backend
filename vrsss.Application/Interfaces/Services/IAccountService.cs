using vrsss.Application.DTOs.Auth;

namespace vrsss.Application.Interfaces.Services;

/// <summary>What people do with their own account.</summary>
public interface IAccountService
{
    /// <summary>Creates an account that cannot sign in until an admin approves it.</summary>
    Task RegisterAsync(RegisterDto dto, CancellationToken ct);

    /// <summary>Signs out every browser and returns a new sign-in for this one.</summary>
    Task<LoginResultDto> ChangePasswordAsync(int userId, int sessionId, ChangePasswordDto dto, CancellationToken ct);
}
