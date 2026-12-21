using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Auth;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Security;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly IUserSessionService _userSessionService;

    public AuthService(IUserRepository userRepository, IPasswordService passwordService, IUserSessionService userSessionService)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _userSessionService = userSessionService;
    }

    public async Task<LoginResultDto> LoginAsync(LoginDto dto, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var user = await _userRepository.GetByEmailAsync(User.NormalizeEmail(dto.Email), ct) ?? throw WrongLogin();
        if (user.IsLocked(now))
        {
            throw Locked();
        }

        if (!_passwordService.Matches(user.Password, dto.Password))
        {
            user.RecordFailedLogin(now);
            await _userRepository.UpdateAsync(user, ct);
            throw user.IsLocked(now) ? Locked() : WrongLogin();
        }

        // Told only to someone who knows the password.
        if (user.Status != UserStatus.Active)
        {
            throw AppException.Forbidden("Your account is switched off. Ask your administrator.");
        }

        // An account from before passwords were stored as typed: keep the typed password from now on.
        if (_passwordService.IsOldHash(user.Password))
        {
            user.SetPassword(dto.Password, user.MustChangePassword);
        }

        user.RecordLogin(now);
        await _userRepository.UpdateAsync(user, ct);
        return await _userSessionService.StartAsync(user, ct);
    }

    private static AppException WrongLogin() => AppException.Unauthorized("The email or password is not correct.");

    private static AppException Locked() => AppException.Locked(
        $"Too many wrong passwords. Try again after {User.LockTime.TotalMinutes:0} minutes or ask your administrator.");
}
