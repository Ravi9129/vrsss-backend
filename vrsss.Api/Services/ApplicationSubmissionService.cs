using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class ApplicationSubmissionService : IApplicationSubmissionService
{
    private readonly ICityRepository _cityRepository;
    private readonly ICandidateRepository _candidateRepository;
    private readonly ICandidateResumeRepository _candidateResumeRepository;
    private readonly IResumeService _resumeService;
    private readonly IJobApplicationFactory _jobApplicationFactory;
    private readonly IApplicationRegistrar _applicationRegistrar;

    public ApplicationSubmissionService(
        ICityRepository cityRepository,
        ICandidateRepository candidateRepository,
        ICandidateResumeRepository candidateResumeRepository,
        IResumeService resumeService,
        IJobApplicationFactory jobApplicationFactory,
        IApplicationRegistrar applicationRegistrar)
    {
        _cityRepository = cityRepository;
        _candidateRepository = candidateRepository;
        _candidateResumeRepository = candidateResumeRepository;
        _resumeService = resumeService;
        _jobApplicationFactory = jobApplicationFactory;
        _applicationRegistrar = applicationRegistrar;
    }

    public async Task SubmitAsync(SubmitJobApplicationDto dto, int? candidateId, CancellationToken ct)
    {
        if (!await _cityRepository.ExistsAsync(dto.CityId, ct))
        {
            throw AppException.BadRequest("Select a location from the list.");
        }

        // Without a job code it is a general application.
        var job = string.IsNullOrWhiteSpace(dto.JobCode)
            ? null
            : await _applicationRegistrar.GetOpenJobAsync(Job.IdFromCode(dto.JobCode.Trim()) ?? 0, ct);
        var resume = await _resumeService.ReadAsync(dto.Resume, ct);
        var candidate = candidateId is { } id ? await _candidateRepository.GetActiveAsync(id, ct) : null;
        await _applicationRegistrar.RegisterAsync(_jobApplicationFactory.Create(dto, job?.JobId, resume, candidate), job, ct);
    }

    public async Task SubmitFromProfileAsync(int candidateId, QuickApplyDto dto, CancellationToken ct)
    {
        var candidate = await _candidateRepository.GetActiveAsync(candidateId, ct)
            ?? throw AppException.Unauthorized("Please sign in again.");
        var resume = await _candidateResumeRepository.GetAsync(candidateId, ct);
        if (resume is null || !candidate.HasFullProfile)
        {
            throw AppException.BadRequest("Add your resume, skills, education and city to your profile first. Then one click is enough.");
        }

        var job = await _applicationRegistrar.GetOpenJobAsync(dto.JobId, ct);
        await _applicationRegistrar.RegisterAsync(_jobApplicationFactory.CreateFromProfile(candidate, resume, job), job, ct);
    }
}
