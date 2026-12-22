using vrsss.Api.DTOs.Auth;

namespace vrsss.Api.Interfaces.Services;

public interface IPasswordResetService
{
    /// <summary>Emails a link when the account exists. The caller never learns whether it does.</summary>
    Task RequestAsync(ForgotPasswordDto dto, CancellationToken ct);
    Task ResetAsync(ResetPasswordDto dto, CancellationToken ct);
}
