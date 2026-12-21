namespace vrsss.Api.DTOs.Candidates;

public class CandidateDto
{
    public int CandidateId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string MobileNumber { get; set; } = "";
}
