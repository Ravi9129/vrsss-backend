using vrsss.Application.Common.Exceptions;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.External;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;
using vrsss.Domain.Enums;

namespace vrsss.Application.Services;

public class SessionService(ISessionRepository sessions, ITokenService tokens) : ISessionService
{
    public async Task<User?> GetUserAsync(int userId, int sessionId, CancellationToken ct)
    {
        var session = await sessions.GetRunningAsync(sessionId, userId, ct);
        return session?.User.Status == UserStatus.Active ? session.User : null;
    }

    public async Task<LoginResultDto> StartAsync(User user, CancellationToken ct)
    {
        await sessions.DeleteExpiredAsync(user.Id, ct);

        var token = tokens.CreateRefreshToken();
        var session = new UserSession { UserId = user.Id, TokenHash = token.Hash, ExpiresAt = token.ExpiresAt };
        await sessions.AddAsync(session, ct);
        return CreateResult(user, session.Id, token);
    }

    public async Task<LoginResultDto> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var hash = tokens.HashRefreshToken(refreshToken);
        var session = await sessions.GetByTokenHashAsync(hash, ct);
        if (session is null || session.ExpiresAt <= DateTimeOffset.UtcNow || session.User.Status != UserStatus.Active)
        {
            throw Ended();
        }

        // A used token came back: somebody has a copy, so this sign-in is closed for both.
        if (session.TokenHash != hash)
        {
            await sessions.DeleteAsync(session, ct);
            throw Ended();
        }

        var token = tokens.CreateRefreshToken();
        return await sessions.TryRotateAsync(session, token.Hash, token.ExpiresAt, ct)
            ? CreateResult(session.User, session.Id, token)
            : throw Ended();
    }

    public async Task EndAsync(string refreshToken, CancellationToken ct)
    {
        var session = await sessions.GetByTokenHashAsync(tokens.HashRefreshToken(refreshToken), ct);
        if (session is not null)
        {
            await sessions.DeleteAsync(session, ct);
        }
    }

    public Task EndAllAsync(int userId, CancellationToken ct) => sessions.DeleteForUserAsync(userId, ct);

    private LoginResultDto CreateResult(User user, int sessionId, RefreshToken refreshToken)
    {
        var access = tokens.CreateAccessToken(user.Id, sessionId);
        return new LoginResultDto(access.Value, access.ExpiresInSeconds, refreshToken.Value, LoginUserDto.From(user));
    }

    private static AppException Ended() => AppException.Unauthorized("Your session has ended. Please sign in again.");
}
