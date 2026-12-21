using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class InterviewService : IInterviewService
{
    private readonly IInterviewRepository _interviewRepository;
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IInterviewFactory _interviewFactory;

    public InterviewService(
        IInterviewRepository interviewRepository,
        IJobApplicationRepository jobApplicationRepository,
        IInterviewFactory interviewFactory)
    {
        _interviewRepository = interviewRepository;
        _jobApplicationRepository = jobApplicationRepository;
        _interviewFactory = interviewFactory;
    }

    public async Task<List<InterviewDto>> ListAsync(CancellationToken ct) =>
        (await _interviewRepository.ListAsync(ct)).ConvertAll(interview => interview.ToDto());

    public async Task CreateAsync(SaveInterviewDto dto, CancellationToken ct)
    {
        if (await _jobApplicationRepository.GetByIdAsync(dto.JobApplicationId, ct) is null)
        {
            throw AppException.BadRequest("Select a candidate from the list.");
        }
        CheckTime(dto);
        await _interviewRepository.AddAsync(_interviewFactory.Create(dto), ct);
    }

    public async Task UpdateAsync(int interviewId, SaveInterviewDto dto, CancellationToken ct)
    {
        var interview = await GetAsync(interviewId, ct);
        CheckTime(dto);
        _interviewFactory.Apply(interview, dto);
        await _interviewRepository.UpdateAsync(interview, ct);
    }

    public async Task DeleteAsync(int interviewId, CancellationToken ct) =>
        await _interviewRepository.DeleteAsync(await GetAsync(interviewId, ct), ct);

    private async Task<Interview> GetAsync(int interviewId, CancellationToken ct) =>
        await _interviewRepository.GetByIdAsync(interviewId, ct) ?? throw AppException.NotFound("This interview no longer exists.");

    private static void CheckTime(SaveInterviewDto dto)
    {
        if (dto.ScheduledAt == default)
        {
            throw AppException.BadRequest("Choose the date and time of the interview.");
        }
    }
}
