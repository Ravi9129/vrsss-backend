using vrsss.Api.Enums;

namespace vrsss.Api.Entities;

/// <summary>How one team member rated the candidate in one interview, each point from 1 to 5.</summary>
public class InterviewScorecard
{
    public int InterviewScorecardId { get; set; }
    public int InterviewId { get; set; }
    public Interview Interview { get; set; } = null!;

    /// <summary>Empty after the team member was deleted; the name stays.</summary>
    public int? ReviewerId { get; set; }
    public User? Reviewer { get; set; }
    public string ReviewerName { get; set; } = "";
    public int TechnicalRating { get; set; }
    public int CommunicationRating { get; set; }
    public int ProblemSolvingRating { get; set; }
    public Recommendation Recommendation { get; set; }
    public string Comment { get; set; } = "";
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
