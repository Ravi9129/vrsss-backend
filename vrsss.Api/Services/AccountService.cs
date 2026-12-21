using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Auth;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Security;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class AccountService : IAccountService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly IUserSessionService _userSessionService;

    public AccountService(
        IUserRepository userRepository,
        IPasswordService passwordService,
        IUserSessionService userSessionService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _userSessionService = userSessionService;
    }

    public async Task<LoginUserDto> GetCurrentAsync(int userId, int sessionId, CancellationToken ct) =>
        (await GetUserAsync(userId, sessionId, ct)).ToLoginDto();

    public async Task<LoginResultDto> ChangePasswordAsync(
        int userId, int sessionId, ChangePasswordDto dto, CancellationToken ct)
    {
        var user = await GetUserAsync(userId, sessionId, ct);

        if (!_passwordService.Matches(user.Password, dto.CurrentPassword))
        {
            throw AppException.BadRequest("The current password is not correct.");
        }
        if (dto.NewPassword == dto.CurrentPassword)
        {
            throw AppException.BadRequest("Choose a password that is different from the current one.");
        }

        user.SetPassword(dto.NewPassword, mustChange: false);
        await _userRepository.UpdateAsync(user, ct);
        await _userSessionService.EndAllAsync(userId, ct);
        return await _userSessionService.StartAsync(user, ct);
    }

    private async Task<User> GetUserAsync(int userId, int sessionId, CancellationToken ct) =>
        await _userSessionService.GetUserAsync(userId, sessionId, ct)
        ?? throw AppException.Unauthorized("Please sign in again.");
}
