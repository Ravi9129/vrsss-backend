using vrsss.Api.Common.Exceptions;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Jobs;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class JobService : IJobService
{
    private readonly IJobRepository _jobRepository;
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IJobMasterRepository _jobMasterRepository;
    private readonly ICityRepository _cityRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IRecruiterService _recruiterService;
    private readonly IJobAlertService _jobAlertService;
    private readonly IJobFactory _jobFactory;

    public JobService(
        IJobRepository jobRepository,
        IJobApplicationRepository jobApplicationRepository,
        IJobMasterRepository jobMasterRepository,
        ICityRepository cityRepository,
        IClientRepository clientRepository,
        IRecruiterService recruiterService,
        IJobAlertService jobAlertService,
        IJobFactory jobFactory)
    {
        _jobRepository = jobRepository;
        _jobApplicationRepository = jobApplicationRepository;
        _jobMasterRepository = jobMasterRepository;
        _cityRepository = cityRepository;
        _clientRepository = clientRepository;
        _recruiterService = recruiterService;
        _jobAlertService = jobAlertService;
        _jobFactory = jobFactory;
    }

    public async Task<PagedResult<JobDto>> ListAsync(JobFilterDto filter, CancellationToken ct)
    {
        var page = await _jobRepository.ListAsync(filter, ct);
        return new PagedResult<JobDto>(await CountProgressAsync(page.Items, ct), page.Total, page.Page, page.PageSize);
    }

    public async Task<JobDto> GetAsync(int jobId, CancellationToken ct) =>
        (await CountProgressAsync([await GetJobAsync(jobId, ct)], ct))[0];

    public async Task<List<JobOptionDto>> ListOptionsAsync(CancellationToken ct) =>
        (await _jobRepository.ListAllAsync(ct)).ConvertAll(job => job.ToOptionDto());

    public async Task<PagedResult<PublicJobDto>> ListPublicAsync(PublicJobFilterDto filter, CancellationToken ct) =>
        (await _jobRepository.ListOpenAsync(filter, IndiaTime.Today(), ct)).Convert(job => job.ToPublicDto());

    public async Task<PublicJobDto> GetPublicAsync(int jobId, CancellationToken ct) =>
        await _jobRepository.GetActiveAsync(jobId, ct) is { } job && job.AcceptsApplications(IndiaTime.Today())
            ? job.ToPublicDto()
            : throw AppException.NotFound("This job is no longer open.");

    public Task<PublicJobOptionsDto> GetPublicOptionsAsync(CancellationToken ct) =>
        _jobRepository.GetOpenOptionsAsync(IndiaTime.Today(), ct);

    public async Task<List<JobDto>> CountProgressAsync(List<Job> jobs, CancellationToken ct)
    {
        var hiredStatusNames = (await _jobMasterRepository.ListAsync([JobMasterKind.ApplicationStatus], ct))
            .Where(status => status.Outcome == ApplicationOutcome.Hired).Select(status => status.Name).ToList();
        var progress = await _jobApplicationRepository.CountByJobAsync(jobs.ConvertAll(job => job.JobId), hiredStatusNames, ct);
        return jobs.ConvertAll(job => job.ToDto(progress.GetValueOrDefault(job.JobId)));
    }

    public async Task CreateAsync(SaveJobDto dto, CancellationToken ct)
    {
        await CheckAsync(dto, ct);
        var job = _jobFactory.Create(dto);
        await _jobRepository.AddAsync(job, ct);
        await _jobAlertService.SendAsync(job, ct);
    }

    public async Task UpdateAsync(int jobId, SaveJobDto dto, CancellationToken ct)
    {
        var job = await GetJobAsync(jobId, ct);
        await CheckAsync(dto, ct);
        _jobFactory.Apply(job, dto);
        await _jobRepository.UpdateAsync(job, ct);
        await _jobAlertService.SendAsync(job, ct);
    }

    public async Task ChangeStatusAsync(int jobId, ChangeJobStatusDto dto, CancellationToken ct)
    {
        var job = await GetJobAsync(jobId, ct);
        if (dto.Status == JobStatus.Open && job.LastDate < IndiaTime.Today())
        {
            throw AppException.BadRequest("The last date of this job is over. Edit the job and choose a new last date.");
        }
        job.Status = dto.Status!.Value;
        await _jobRepository.UpdateAsync(job, ct);
        await _jobAlertService.SendAsync(job, ct);
    }

    public async Task DeleteAsync(int jobId, CancellationToken ct)
    {
        var job = await GetJobAsync(jobId, ct);
        job.IsActive = false;
        await _jobRepository.UpdateAsync(job, ct);
    }

    private async Task<Job> GetJobAsync(int jobId, CancellationToken ct) =>
        await _jobRepository.GetActiveAsync(jobId, ct) ?? throw AppException.NotFound("This job no longer exists.");

    private async Task CheckAsync(SaveJobDto dto, CancellationToken ct)
    {
        if (!await _cityRepository.ExistsAsync(dto.CityId, ct))
        {
            throw AppException.BadRequest("Select a work location from the list.");
        }
        if (dto.ClientId is { } clientId && !await _clientRepository.ExistsActiveAsync(clientId, ct))
        {
            throw AppException.BadRequest("Select a client from the list.");
        }
        await _recruiterService.EnsureExistsAsync(dto.RecruiterId, ct);
    }
}
