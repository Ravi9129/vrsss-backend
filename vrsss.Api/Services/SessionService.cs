using vrsss.Api.Common.Exceptions;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Auth;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Security;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessions;
    private readonly ITokenService _tokens;

    public SessionService(ISessionRepository sessions, ITokenService tokens)
    {
        _sessions = sessions;
        _tokens = tokens;
    }

    public async Task<User?> GetUserAsync(int userId, int sessionId, CancellationToken ct)
    {
        var session = await _sessions.GetRunningAsync(sessionId, userId, ct);
        return session?.User.Status == UserStatus.Active ? session.User : null;
    }

    public async Task<LoginResultDto> StartAsync(User user, CancellationToken ct)
    {
        await _sessions.DeleteExpiredAsync(user.Id, ct);

        var token = _tokens.CreateRefreshToken();
        var session = new UserSession { UserId = user.Id, TokenHash = token.Hash, ExpiresAt = token.ExpiresAt };
        await _sessions.AddAsync(session, ct);
        return CreateResult(user, session.Id, token);
    }

    public async Task<LoginResultDto> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var hash = _tokens.HashRefreshToken(refreshToken);
        var session = await _sessions.GetByTokenHashAsync(hash, ct);
        if (session is null || session.ExpiresAt <= DateTimeOffset.UtcNow || session.User.Status != UserStatus.Active)
        {
            throw Ended();
        }

        // A used token came back: somebody has a copy, so this sign-in is closed for both.
        if (session.TokenHash != hash)
        {
            await _sessions.DeleteAsync(session, ct);
            throw Ended();
        }

        var token = _tokens.CreateRefreshToken();
        return await _sessions.TryRotateAsync(session, token.Hash, token.ExpiresAt, ct)
            ? CreateResult(session.User, session.Id, token)
            : throw Ended();
    }

    public async Task EndAsync(string refreshToken, CancellationToken ct)
    {
        var session = await _sessions.GetByTokenHashAsync(_tokens.HashRefreshToken(refreshToken), ct);
        if (session is not null)
        {
            await _sessions.DeleteAsync(session, ct);
        }
    }

    public Task EndAllAsync(int userId, CancellationToken ct) => _sessions.DeleteForUserAsync(userId, ct);

    private LoginResultDto CreateResult(User user, int sessionId, RefreshToken refreshToken)
    {
        var access = _tokens.CreateAccessToken(user.Id, sessionId);
        return new LoginResultDto
        {
            Token = access.Value,
            ExpiresIn = access.ExpiresInSeconds,
            RefreshToken = refreshToken.Value,
            User = user.ToLoginDto()
        };
    }

    private static AppException Ended() => AppException.Unauthorized("Your session has ended. Please sign in again.");
}
