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
    private readonly IUserRepository _users;
    private readonly IPasswordService _passwords;
    private readonly ISessionService _sessions;

    public AuthService(IUserRepository users, IPasswordService passwords, ISessionService sessions)
    {
        _users = users;
        _passwords = passwords;
        _sessions = sessions;
    }

    public async Task<LoginResultDto> LoginAsync(LoginDto dto, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var user = await _users.GetByEmailAsync(User.NormalizeEmail(dto.Email), ct) ?? throw WrongLogin();
        if (user.IsLocked(now))
        {
            throw Locked();
        }

        if (!_passwords.Verify(user.PasswordHash, dto.Password))
        {
            user.RecordFailedLogin(now);
            await _users.UpdateAsync(user, ct);
            throw user.IsLocked(now) ? Locked() : WrongLogin();
        }

        // Told only to someone who knows the password.
        if (user.Status != UserStatus.Active)
        {
            throw AppException.Forbidden(user.Status == UserStatus.Pending
                ? "Your account is waiting for approval by an administrator."
                : "Your account is switched off. Ask your administrator.");
        }

        user.RecordLogin(now);
        await _users.UpdateAsync(user, ct);
        return await _sessions.StartAsync(user, ct);
    }

    private static AppException WrongLogin() => AppException.Unauthorized("The email or password is not correct.");

    private static AppException Locked() => AppException.Locked(
        $"Too many wrong passwords. Try again after {User.LockTime.TotalMinutes:0} minutes or ask your administrator.");
}
