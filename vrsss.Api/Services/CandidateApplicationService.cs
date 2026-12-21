using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class CandidateApplicationService : ICandidateApplicationService
{
    private readonly ICandidateRepository _candidateRepository;
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IInterviewRepository _interviewRepository;

    public CandidateApplicationService(
        ICandidateRepository candidateRepository,
        IJobApplicationRepository jobApplicationRepository,
        IInterviewRepository interviewRepository)
    {
        _candidateRepository = candidateRepository;
        _jobApplicationRepository = jobApplicationRepository;
        _interviewRepository = interviewRepository;
    }

    public async Task<List<CandidateApplicationDto>> ListMineAsync(int candidateId, CancellationToken ct)
    {
        if (await _candidateRepository.GetActiveAsync(candidateId, ct) is null)
        {
            throw AppException.Unauthorized("Please sign in again.");
        }
        var applications = await _jobApplicationRepository.ListForCandidateAsync(candidateId, ct);
        var interviews = await _interviewRepository.ListForCandidateAsync(candidateId, ct);
        return applications.ConvertAll(application => application.ToCandidateDto(interviews));
    }
}
