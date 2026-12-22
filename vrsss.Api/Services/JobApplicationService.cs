using vrsss.Api.Common.Exceptions;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

/// <summary>What the team does with applications.</summary>
public class JobApplicationService : IJobApplicationService
{
    private const int PipelineColumnSize = 50;

    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IJobMasterRepository _jobMasterRepository;
    private readonly IResumeService _resumeService;
    private readonly IRecruiterService _recruiterService;
    private readonly IApplicationNotifier _applicationNotifier;

    public JobApplicationService(
        IJobApplicationRepository jobApplicationRepository,
        IJobMasterRepository jobMasterRepository,
        IResumeService resumeService,
        IRecruiterService recruiterService,
        IApplicationNotifier applicationNotifier)
    {
        _jobApplicationRepository = jobApplicationRepository;
        _jobMasterRepository = jobMasterRepository;
        _resumeService = resumeService;
        _recruiterService = recruiterService;
        _applicationNotifier = applicationNotifier;
    }

    public async Task<PagedResult<JobApplicationDto>> ListAsync(JobApplicationFilterDto filter, CancellationToken ct)
    {
        var page = await _jobApplicationRepository.ListAsync(filter, ct);
        var ids = page.Items.ConvertAll(application => application.JobApplicationId);
        var ratings = await _jobApplicationRepository.AverageRatingsAsync(ids, ct);
        return page.Convert(application =>
            application.ToDto(ratings.TryGetValue(application.JobApplicationId, out var rating) ? rating : null));
    }

    public async Task<List<PipelineColumnDto>> ListPipelineAsync(int? jobId, CancellationToken ct)
    {
        var columns = new List<PipelineColumnDto>();
        foreach (var status in await _jobMasterRepository.ListAsync([JobMasterKind.ApplicationStatus], ct))
        {
            var filter = new JobApplicationFilterDto
            {
                JobId = jobId, StatusName = status.Name, HideWithdrawn = true, PageSize = PipelineColumnSize
            };
            var page = await ListAsync(filter, ct);
            columns.Add(new PipelineColumnDto { StatusName = status.Name, Total = page.Total, Items = page.Items });
        }
        return columns;
    }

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

    public async Task<List<ApplicationStatusChangeDto>> ListHistoryAsync(int jobApplicationId, CancellationToken ct)
    {
        if (!await _jobApplicationRepository.ExistsAsync(jobApplicationId, ct))
        {
            throw NoApplication();
        }
        return (await _jobApplicationRepository.ListStatusChangesAsync(jobApplicationId, ct)).ConvertAll(change => change.ToDto());
    }

    public async Task ChangeStatusAsync(int jobApplicationId, ChangeApplicationStatusDto dto, CancellationToken ct)
    {
        var application = await GetAsync(jobApplicationId, ct);
        application.EnsureNotWithdrawn();
        var status = await _jobMasterRepository.GetByNameAsync(JobMasterKind.ApplicationStatus, dto.StatusName.Trim(), ct)
            ?? throw AppException.BadRequest("Select a status from the list.");
        if (application.StatusName == status.Name)
        {
            return;
        }

        application.MoveTo(status.Name, DateTimeOffset.UtcNow);
        await _jobApplicationRepository.UpdateAsync(application, ct);
        await _applicationNotifier.StatusChangedAsync(application, ct);
    }

    public async Task AssignRecruiterAsync(int jobApplicationId, AssignRecruiterDto dto, CancellationToken ct)
    {
        var application = await GetAsync(jobApplicationId, ct);
        await _recruiterService.EnsureExistsAsync(dto.RecruiterId, ct);
        application.RecruiterId = dto.RecruiterId;
        await _jobApplicationRepository.UpdateAsync(application, ct);
    }

    private async Task<JobApplication> GetAsync(int jobApplicationId, CancellationToken ct) =>
        await _jobApplicationRepository.GetByIdAsync(jobApplicationId, ct) ?? throw NoApplication();

    private static AppException NoApplication() => AppException.NotFound("This application no longer exists.");
}
