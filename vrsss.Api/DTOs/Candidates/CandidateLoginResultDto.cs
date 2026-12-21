namespace vrsss.Api.DTOs.Candidates;

public class CandidateLoginResultDto
{
    public string Token { get; set; } = "";

    /// <summary>Seconds until the candidate has to sign in again.</summary>
    public int ExpiresIn { get; set; }
    public CandidateDto Candidate { get; set; } = new();
}
