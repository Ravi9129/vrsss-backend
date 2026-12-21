using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class JobApplicationService : IJobApplicationService
{
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IJobRepository _jobRepository;
    private readonly ICityRepository _cityRepository;
    private readonly IJobMasterRepository _jobMasterRepository;
    private readonly IResumeService _resumeService;
    private readonly IJobApplicationFactory _jobApplicationFactory;

    public JobApplicationService(
        IJobApplicationRepository jobApplicationRepository,
        IJobRepository jobRepository,
        ICityRepository cityRepository,
        IJobMasterRepository jobMasterRepository,
        IResumeService resumeService,
        IJobApplicationFactory jobApplicationFactory)
    {
        _jobApplicationRepository = jobApplicationRepository;
        _jobRepository = jobRepository;
        _cityRepository = cityRepository;
        _jobMasterRepository = jobMasterRepository;
        _resumeService = resumeService;
        _jobApplicationFactory = jobApplicationFactory;
    }

    public async Task<List<JobApplicationDto>> ListAsync(CancellationToken ct) =>
        (await _jobApplicationRepository.ListAsync(ct)).ConvertAll(application => application.ToDto());

    public async Task<ResumeFileDto> GetResumeAsync(int jobApplicationId, CancellationToken ct)
    {
        var application = await _jobApplicationRepository.GetWithResumeAsync(jobApplicationId, ct);
        if (application?.Resume is not { } resume)
        {
            throw AppException.NotFound("This resume no longer exists.");
        }
        return new ResumeFileDto
        {
            FileName = application.ResumeName,
            ContentType = _resumeService.GetContentType(application.ResumeName),
            Content = resume.Content
        };
    }

    public async Task SubmitAsync(SubmitJobApplicationDto dto, int? candidateId, CancellationToken ct)
    {
        if (!await _cityRepository.ExistsAsync(dto.CityId, ct))
        {
            throw AppException.BadRequest("Select a location from the list.");
        }

        var jobId = await FindJobIdAsync(dto.JobCode, ct);
        var resume = await _resumeService.ReadAsync(dto.Resume, ct);
        var statuses = await _jobMasterRepository.ListAsync([JobMasterKind.ApplicationStatus], ct);
        var firstStatus = statuses.FirstOrDefault()?.Name ?? "";
        await _jobApplicationRepository.AddAsync(_jobApplicationFactory.Create(dto, jobId, resume, candidateId, firstStatus), ct);
    }

    public async Task ChangeStatusAsync(int jobApplicationId, ChangeApplicationStatusDto dto, CancellationToken ct)
    {
        var application = await _jobApplicationRepository.GetByIdAsync(jobApplicationId, ct)
            ?? throw AppException.NotFound("This application no longer exists.");
        var status = await _jobMasterRepository.GetByNameAsync(JobMasterKind.ApplicationStatus, dto.StatusName.Trim(), ct)
            ?? throw AppException.BadRequest("Select a status from the list.");
        if (application.StatusName == status.Name)
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        application.StatusName = status.Name;
        application.StatusUpdatedAt = now;
        application.StatusChanges.Add(new ApplicationStatusChange { StatusName = status.Name, ChangedAt = now });
        await _jobApplicationRepository.UpdateAsync(application, ct);
    }

    private async Task<int?> FindJobIdAsync(string? jobCode, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(jobCode))
        {
            return null;
        }

        var job = Job.IdFromCode(jobCode.Trim()) is { } jobId ? await _jobRepository.GetActiveAsync(jobId, ct) : null;
        return job?.JobId ?? throw AppException.BadRequest("This job is no longer open.");
    }
}
