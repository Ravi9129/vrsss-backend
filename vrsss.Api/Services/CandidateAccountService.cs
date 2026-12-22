using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Auth;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Security;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class CandidateAccountService : ICandidateAccountService
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICandidateFactory _candidateFactory;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;

    public CandidateAccountService(
        ICandidateRepository candidateRepository,
        IUserRepository userRepository,
        ICandidateFactory candidateFactory,
        IPasswordService passwordService,
        ITokenService tokenService)
    {
        _candidateRepository = candidateRepository;
        _userRepository = userRepository;
        _candidateFactory = candidateFactory;
        _passwordService = passwordService;
        _tokenService = tokenService;
    }

    public async Task<CandidateLoginResultDto> RegisterAsync(RegisterCandidateDto dto, CancellationToken ct)
    {
        var email = Candidate.NormalizeEmail(dto.Email);
        // One sign-in page serves both, so an email can belong to only one of them.
        if (await _candidateRepository.EmailExistsAsync(email, ct) || await _userRepository.GetByEmailAsync(email, ct) is not null)
        {
            throw AppException.Conflict("An account with this email already exists. Sign in instead.");
        }
        var candidate = _candidateFactory.Create(dto);
        await _candidateRepository.AddAsync(candidate, ct);
        return SignIn(candidate);
    }

    public async Task<CandidateLoginResultDto> LoginAsync(CandidateLoginDto dto, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var candidate = await _candidateRepository.GetByEmailAsync(Candidate.NormalizeEmail(dto.Email), ct) ?? throw WrongLogin();
        if (candidate.IsLocked(now))
        {
            throw Locked();
        }
        if (!_passwordService.Matches(candidate.Password, dto.Password))
        {
            candidate.RecordFailedLogin(now);
            await _candidateRepository.UpdateAsync(candidate, ct);
            throw candidate.IsLocked(now) ? Locked() : WrongLogin();
        }
        if (!candidate.IsActive)
        {
            throw AppException.Forbidden("This account is switched off. Please contact VRSSS.");
        }

        if (_passwordService.IsOldHash(candidate.Password))
        {
            candidate.Password = dto.Password;
        }
        candidate.RecordLogin();
        await _candidateRepository.UpdateAsync(candidate, ct);
        return SignIn(candidate);
    }

    public async Task<CandidateDto> GetCurrentAsync(int candidateId, CancellationToken ct) =>
        (await GetActiveAsync(candidateId, ct)).ToDto();

    public async Task<CandidateDto> UpdateAsync(int candidateId, UpdateCandidateDto dto, CancellationToken ct)
    {
        var candidate = await GetActiveAsync(candidateId, ct);
        _candidateFactory.Apply(candidate, dto);
        await _candidateRepository.UpdateAsync(candidate, ct);
        return candidate.ToDto();
    }

    public async Task ChangePasswordAsync(int candidateId, ChangePasswordDto dto, CancellationToken ct)
    {
        var candidate = await GetActiveAsync(candidateId, ct);
        if (!_passwordService.Matches(candidate.Password, dto.CurrentPassword))
        {
            throw AppException.BadRequest("The current password is not correct.");
        }
        if (dto.NewPassword == dto.CurrentPassword)
        {
            throw AppException.BadRequest("Choose a password that is different from the current one.");
        }
        candidate.Password = dto.NewPassword;
        await _candidateRepository.UpdateAsync(candidate, ct);
    }

    private async Task<Candidate> GetActiveAsync(int candidateId, CancellationToken ct) =>
        await _candidateRepository.GetActiveAsync(candidateId, ct) ?? throw AppException.Unauthorized("Please sign in again.");

    private CandidateLoginResultDto SignIn(Candidate candidate)
    {
        var token = _tokenService.CreateCandidateToken(candidate.CandidateId);
        return new CandidateLoginResultDto { Token = token.Value, ExpiresIn = token.ExpiresInSeconds, Candidate = candidate.ToDto() };
    }

    private static AppException WrongLogin() => AppException.Unauthorized("The email or password is not correct.");

    private static AppException Locked() => AppException.Locked(
        $"Too many wrong passwords. Try again after {Candidate.LockTime.TotalMinutes:0} minutes.");
}
