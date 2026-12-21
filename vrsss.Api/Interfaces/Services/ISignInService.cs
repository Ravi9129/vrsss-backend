using vrsss.Api.DTOs.Auth;

namespace vrsss.Api.Interfaces.Services;

public interface ISignInService
{
    /// <summary>Signs in a team member when the email belongs to the team, otherwise a candidate.</summary>
    Task<SignInResultDto> SignInAsync(LoginDto dto, CancellationToken ct);
}
