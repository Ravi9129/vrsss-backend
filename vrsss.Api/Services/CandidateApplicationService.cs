using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class CandidateApplicationService : ICandidateApplicationService
{
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IInterviewRepository _interviewRepository;
    private readonly IOfferRepository _offerRepository;
    private readonly IApplicationNotifier _applicationNotifier;

    public CandidateApplicationService(
        IJobApplicationRepository jobApplicationRepository,
        IInterviewRepository interviewRepository,
        IOfferRepository offerRepository,
        IApplicationNotifier applicationNotifier)
    {
        _jobApplicationRepository = jobApplicationRepository;
        _interviewRepository = interviewRepository;
        _offerRepository = offerRepository;
        _applicationNotifier = applicationNotifier;
    }

    public async Task<List<CandidateApplicationDto>> ListMineAsync(int candidateId, CancellationToken ct)
    {
        var applications = await _jobApplicationRepository.ListForCandidateAsync(candidateId, ct);
        var interviews = await _interviewRepository.ListForCandidateAsync(candidateId, ct);
        var offers = await _offerRepository.ListForCandidateAsync(candidateId, ct);
        return applications.ConvertAll(application => application.ToCandidateDto(
            interviews, offers.FirstOrDefault(offer => offer.JobApplicationId == application.JobApplicationId)));
    }

    public async Task WithdrawAsync(int candidateId, int jobApplicationId, CancellationToken ct)
    {
        var application = await _jobApplicationRepository.GetByIdAsync(jobApplicationId, ct);
        if (application is null || application.CandidateId != candidateId)
        {
            throw AppException.NotFound("This application no longer exists.");
        }
        if (application.WithdrawnAt is not null)
        {
            return;
        }
        await _jobApplicationRepository.WithdrawAsync(application, DateTimeOffset.UtcNow, ct);
        await _applicationNotifier.WithdrawnAsync(application, ct);
    }
}
