using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Auth;

/// <summary>The result of the one sign-in page: exactly one of Team and Candidate is set.</summary>
public class SignInResultDto
{
    public AccountType AccountType { get; set; }
    public LoginResultDto? Team { get; set; }
    public CandidateLoginResultDto? Candidate { get; set; }
}
