using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Auth;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Security;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class PasswordResetService : IPasswordResetService
{
    private readonly IUserRepository _userRepository;
    private readonly ICandidateRepository _candidateRepository;
    private readonly IPasswordResetRepository _passwordResetRepository;
    private readonly IUserSessionService _userSessionService;
    private readonly ITokenService _tokenService;
    private readonly IEmailFactory _emailFactory;
    private readonly IEmailMessageRepository _emailMessageRepository;

    public PasswordResetService(
        IUserRepository userRepository,
        ICandidateRepository candidateRepository,
        IPasswordResetRepository passwordResetRepository,
        IUserSessionService userSessionService,
        ITokenService tokenService,
        IEmailFactory emailFactory,
        IEmailMessageRepository emailMessageRepository)
    {
        _userRepository = userRepository;
        _candidateRepository = candidateRepository;
        _passwordResetRepository = passwordResetRepository;
        _userSessionService = userSessionService;
        _tokenService = tokenService;
        _emailFactory = emailFactory;
        _emailMessageRepository = emailMessageRepository;
    }

    public async Task RequestAsync(ForgotPasswordDto dto, CancellationToken ct)
    {
        var email = User.NormalizeEmail(dto.Email);
        if (await _userRepository.GetByEmailAsync(email, ct) is { } user)
        {
            if (user.Status == UserStatus.Active)
            {
                await SendLinkAsync(AccountType.Team, user.UserId, email, user.FullName, ct);
            }
        }
        else if (await _candidateRepository.GetByEmailAsync(email, ct) is { IsActive: true } candidate)
        {
            await SendLinkAsync(AccountType.Candidate, candidate.CandidateId, email, candidate.FullName, ct);
        }
    }

    public async Task ResetAsync(ResetPasswordDto dto, CancellationToken ct)
    {
        var reset = await _passwordResetRepository.TakeAsync(_tokenService.HashRefreshToken(dto.Token), ct) ?? throw Expired();
        if (reset.AccountType == AccountType.Team)
        {
            await ResetUserAsync(reset.AccountId, dto.NewPassword, ct);
        }
        else
        {
            await ResetCandidateAsync(reset.AccountId, dto.NewPassword, ct);
        }
    }

    private async Task SendLinkAsync(AccountType accountType, int accountId, string email, string fullName, CancellationToken ct)
    {
        var token = _tokenService.CreateRefreshToken();
        await _passwordResetRepository.ReplaceAsync(new PasswordReset
        {
            AccountType = accountType,
            AccountId = accountId,
            TokenHash = token.Hash,
            ExpiresAt = DateTimeOffset.UtcNow + PasswordReset.ValidFor
        }, ct);
        await _emailMessageRepository.AddAsync([_emailFactory.PasswordReset(email, fullName, token.Value)], ct);
    }

    private async Task ResetUserAsync(int userId, string password, CancellationToken ct)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct);
        if (user is not { Status: UserStatus.Active })
        {
            throw Expired();
        }
        user.SetPassword(password, mustChange: false);
        await _userRepository.UpdateAsync(user, ct);
        await _userSessionService.EndAllAsync(userId, ct);
    }

    private async Task ResetCandidateAsync(int candidateId, string password, CancellationToken ct)
    {
        var candidate = await _candidateRepository.GetActiveAsync(candidateId, ct) ?? throw Expired();
        candidate.Password = password;
        candidate.RecordLogin();
        await _candidateRepository.UpdateAsync(candidate, ct);
    }

    private static AppException Expired() => AppException.BadRequest("This link was already used or is too old. Ask for a new one.");
}
