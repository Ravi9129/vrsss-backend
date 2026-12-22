using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface IInterviewScorecardFactory
{
    InterviewScorecard Create(SaveInterviewScorecardDto dto, int interviewId, User reviewer);
    void Apply(InterviewScorecard scorecard, SaveInterviewScorecardDto dto);
}
