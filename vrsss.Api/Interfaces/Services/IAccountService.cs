using vrsss.Api.DTOs.Auth;

namespace vrsss.Api.Interfaces.Services;

/// <summary>What people do with their own account.</summary>
public interface IAccountService
{
    /// <summary>Creates an account that cannot sign in until an admin approves it.</summary>

    /// <summary>The signed-in user with the access they have right now.</summary>
    Task<LoginUserDto> GetCurrentAsync(int userId, int sessionId, CancellationToken ct);

    /// <summary>Signs out every browser and returns a new sign-in for this one.</summary>
    Task<LoginResultDto> ChangePasswordAsync(int userId, int sessionId, ChangePasswordDto dto, CancellationToken ct);
}
