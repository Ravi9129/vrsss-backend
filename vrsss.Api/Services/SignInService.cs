using vrsss.Api.DTOs.Auth;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class SignInService : ISignInService
{
    private readonly IUserRepository _userRepository;
    private readonly IAuthService _authService;
    private readonly ICandidateAccountService _candidateAccountService;

    public SignInService(IUserRepository userRepository, IAuthService authService, ICandidateAccountService candidateAccountService)
    {
        _userRepository = userRepository;
        _authService = authService;
        _candidateAccountService = candidateAccountService;
    }

    public async Task<SignInResultDto> SignInAsync(LoginDto dto, CancellationToken ct)
    {
        if (await _userRepository.GetByEmailAsync(User.NormalizeEmail(dto.Email), ct) is not null)
        {
            return new SignInResultDto { AccountType = AccountType.Team, Team = await _authService.LoginAsync(dto, ct) };
        }

        var candidate = await _candidateAccountService.LoginAsync(
            new CandidateLoginDto { Email = dto.Email, Password = dto.Password }, ct);
        return new SignInResultDto { AccountType = AccountType.Candidate, Candidate = candidate };
    }
}
