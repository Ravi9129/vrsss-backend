using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Interviews;

public class InterviewScorecardDto
{
    public int InterviewScorecardId { get; set; }
    public int? ReviewerId { get; set; }
    public string ReviewerName { get; set; } = "";
    public int TechnicalRating { get; set; }
    public int CommunicationRating { get; set; }
    public int ProblemSolvingRating { get; set; }
    public Recommendation Recommendation { get; set; }
    public string Comment { get; set; } = "";
    public DateTimeOffset UpdatedAt { get; set; }
}
