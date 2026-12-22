using vrsss.Api.DTOs.Auth;
using vrsss.Api.DTOs.Candidates;

namespace vrsss.Api.Interfaces.Services;

public interface ICandidateAccountService
{
    /// <summary>Creates the account and signs the candidate in.</summary>
    Task<CandidateLoginResultDto> RegisterAsync(RegisterCandidateDto dto, CancellationToken ct);
    /// <summary>Used by the one sign-in page; there is no separate candidate sign-in.</summary>
    Task<CandidateLoginResultDto> LoginAsync(CandidateLoginDto dto, CancellationToken ct);
    Task<CandidateDto> GetCurrentAsync(int candidateId, CancellationToken ct);
    Task<CandidateDto> UpdateAsync(int candidateId, UpdateCandidateDto dto, CancellationToken ct);
    Task ChangePasswordAsync(int candidateId, ChangePasswordDto dto, CancellationToken ct);
}
