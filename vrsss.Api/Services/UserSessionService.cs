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

public class UserSessionService : IUserSessionService
{
    private readonly IUserSessionRepository _userSessionRepository;
    private readonly ITokenService _tokenService;

    public UserSessionService(IUserSessionRepository userSessionRepository, ITokenService tokenService)
    {
        _userSessionRepository = userSessionRepository;
        _tokenService = tokenService;
    }

    public async Task<User?> GetUserAsync(int userId, int sessionId, CancellationToken ct)
    {
        var session = await _userSessionRepository.GetRunningAsync(sessionId, userId, ct);
        return session?.User.Status == UserStatus.Active ? session.User : null;
    }

    public async Task<LoginResultDto> StartAsync(User user, CancellationToken ct)
    {
        await _userSessionRepository.DeleteExpiredAsync(user.UserId, ct);

        var token = _tokenService.CreateRefreshToken();
        var session = new UserSession { UserId = user.UserId, TokenHash = token.Hash, ExpiresAt = token.ExpiresAt };
        await _userSessionRepository.AddAsync(session, ct);
        return CreateResult(user, session.UserSessionId, token);
    }

    public async Task<LoginResultDto> RefreshAsync(string refreshToken, CancellationToken ct)
    {
        var hash = _tokenService.HashRefreshToken(refreshToken);
        var session = await _userSessionRepository.GetByTokenHashAsync(hash, ct);
        if (session is null || session.ExpiresAt <= DateTimeOffset.UtcNow || session.User.Status != UserStatus.Active)
        {
            throw Ended();
        }

        // A used token came back: somebody has a copy, so this sign-in is closed for both.
        if (session.TokenHash != hash)
        {
            await _userSessionRepository.DeleteAsync(session, ct);
            throw Ended();
        }

        var token = _tokenService.CreateRefreshToken();
        return await _userSessionRepository.TryRotateAsync(session, token.Hash, token.ExpiresAt, ct)
            ? CreateResult(session.User, session.UserSessionId, token)
            : throw Ended();
    }

    public async Task EndAsync(string refreshToken, CancellationToken ct)
    {
        var session = await _userSessionRepository.GetByTokenHashAsync(_tokenService.HashRefreshToken(refreshToken), ct);
        if (session is not null)
        {
            await _userSessionRepository.DeleteAsync(session, ct);
        }
    }

    public Task EndAllAsync(int userId, CancellationToken ct) => _userSessionRepository.DeleteForUserAsync(userId, ct);

    private LoginResultDto CreateResult(User user, int sessionId, RefreshToken refreshToken)
    {
        var access = _tokenService.CreateAccessToken(user.UserId, sessionId);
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
