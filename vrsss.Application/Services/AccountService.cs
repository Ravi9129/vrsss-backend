using vrsss.Application.Common.Exceptions;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.External;
using vrsss.Application.Interfaces.Factories;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;

namespace vrsss.Application.Services;

public class AccountService(
    IUserRepository users,
    IPasswordService passwords,
    ISessionService sessions,
    IUserFactory factory) : IAccountService
{
    public async Task RegisterAsync(RegisterDto dto, CancellationToken ct)
    {
        // People never see this field, so a value means a bot filled the form.
        if (!string.IsNullOrEmpty(dto.BotCheck))
        {
            return;
        }

        if (await users.GetByEmailAsync(User.NormalizeEmail(dto.Email), ct) is not null)
        {
            throw AppException.Conflict("An account with this email already exists.");
        }
        await users.AddAsync(factory.CreatePending(dto), ct);
    }

    public async Task<LoginResultDto> ChangePasswordAsync(
        int userId, int sessionId, ChangePasswordDto dto, CancellationToken ct)
    {
        var user = await sessions.GetUserAsync(userId, sessionId, ct)
            ?? throw AppException.Unauthorized("Please sign in again.");

        if (!passwords.Verify(user.PasswordHash, dto.CurrentPassword))
        {
            throw AppException.BadRequest("The current password is not correct.");
        }
        if (dto.NewPassword == dto.CurrentPassword)
        {
            throw AppException.BadRequest("Choose a password that is different from the current one.");
        }

        user.SetPassword(passwords.Hash(dto.NewPassword), mustChange: false);
        await users.UpdateAsync(user, ct);
        await sessions.EndAllAsync(userId, ct);
        return await sessions.StartAsync(user, ct);
    }
}
