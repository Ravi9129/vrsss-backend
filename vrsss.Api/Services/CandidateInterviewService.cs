using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class CandidateInterviewService : ICandidateInterviewService
{
    private readonly IInterviewRepository _interviewRepository;
    private readonly IInterviewNotifier _interviewNotifier;

    public CandidateInterviewService(IInterviewRepository interviewRepository, IInterviewNotifier interviewNotifier)
    {
        _interviewRepository = interviewRepository;
        _interviewNotifier = interviewNotifier;
    }

    public async Task RespondAsync(int candidateId, int interviewId, RespondToInterviewDto dto, CancellationToken ct)
    {
        var interview = await _interviewRepository.GetByIdAsync(interviewId, ct);
        if (interview is null || interview.JobApplication.CandidateId != candidateId)
        {
            throw AppException.NotFound("This interview no longer exists.");
        }
        var now = DateTimeOffset.UtcNow;
        if (interview.Status != InterviewStatus.Scheduled || interview.ScheduledAt <= now)
        {
            throw AppException.Conflict("This interview has started or was cancelled.");
        }
        if (dto.Response is null or InterviewResponse.Waiting)
        {
            throw AppException.BadRequest("Confirm the interview or ask for another time.");
        }
        var asksForTime = dto.Response == InterviewResponse.RescheduleRequested;
        if (asksForTime && (dto.RequestedTime is not { } time || time <= now))
        {
            throw AppException.BadRequest("Choose a time in the future that suits you.");
        }

        interview.CandidateResponse = dto.Response.Value;
        interview.RequestedTime = asksForTime ? dto.RequestedTime!.Value.ToUniversalTime() : null;
        interview.ResponseNote = dto.Note?.Trim() ?? "";
        await _interviewRepository.UpdateAsync(interview, ct);
        await _interviewNotifier.AnsweredAsync(interview, ct);
    }
}
