using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class InterviewScorecardService : IInterviewScorecardService
{
    private readonly IInterviewScorecardRepository _interviewScorecardRepository;
    private readonly IInterviewRepository _interviewRepository;
    private readonly IUserRepository _userRepository;
    private readonly IInterviewScorecardFactory _interviewScorecardFactory;

    public InterviewScorecardService(
        IInterviewScorecardRepository interviewScorecardRepository,
        IInterviewRepository interviewRepository,
        IUserRepository userRepository,
        IInterviewScorecardFactory interviewScorecardFactory)
    {
        _interviewScorecardRepository = interviewScorecardRepository;
        _interviewRepository = interviewRepository;
        _userRepository = userRepository;
        _interviewScorecardFactory = interviewScorecardFactory;
    }

    public async Task<List<InterviewScorecardDto>> ListAsync(int interviewId, CancellationToken ct)
    {
        await EnsureInterviewExistsAsync(interviewId, ct);
        return (await _interviewScorecardRepository.ListAsync(interviewId, ct)).ConvertAll(scorecard => scorecard.ToDto());
    }

    public async Task SaveAsync(int interviewId, SaveInterviewScorecardDto dto, int reviewerId, CancellationToken ct)
    {
        await EnsureInterviewExistsAsync(interviewId, ct);
        if (await _interviewScorecardRepository.GetAsync(interviewId, reviewerId, ct) is { } existing)
        {
            _interviewScorecardFactory.Apply(existing, dto);
            await _interviewScorecardRepository.UpdateAsync(existing, ct);
            return;
        }
        var reviewer = await _userRepository.GetByIdAsync(reviewerId, ct) ?? throw AppException.Unauthorized("Please sign in again.");
        await _interviewScorecardRepository.AddAsync(_interviewScorecardFactory.Create(dto, interviewId, reviewer), ct);
    }

    private async Task EnsureInterviewExistsAsync(int interviewId, CancellationToken ct)
    {
        if (await _interviewRepository.GetByIdAsync(interviewId, ct) is null)
        {
            throw AppException.NotFound("This interview no longer exists.");
        }
    }
}
