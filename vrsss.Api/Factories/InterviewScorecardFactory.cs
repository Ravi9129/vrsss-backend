using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

public class InterviewScorecardFactory : IInterviewScorecardFactory
{
    public InterviewScorecard Create(SaveInterviewScorecardDto dto, int interviewId, User reviewer)
    {
        var scorecard = new InterviewScorecard
        {
            InterviewId = interviewId, ReviewerId = reviewer.UserId, ReviewerName = reviewer.FullName
        };
        Apply(scorecard, dto);
        return scorecard;
    }

    public void Apply(InterviewScorecard scorecard, SaveInterviewScorecardDto dto)
    {
        scorecard.TechnicalRating = dto.TechnicalRating;
        scorecard.CommunicationRating = dto.CommunicationRating;
        scorecard.ProblemSolvingRating = dto.ProblemSolvingRating;
        scorecard.Recommendation = dto.Recommendation!.Value;
        scorecard.Comment = dto.Comment?.Trim() ?? "";
        scorecard.UpdatedAt = DateTimeOffset.UtcNow;
    }
}
