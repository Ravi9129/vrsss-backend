using vrsss.Api.Common.Exceptions;
using vrsss.Api.Common.Models;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Data;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class ApplicationRegistrar : IApplicationRegistrar
{
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IJobRepository _jobRepository;
    private readonly IJobMasterRepository _jobMasterRepository;
    private readonly IDatabaseLock _databaseLock;
    private readonly IApplicationNotifier _applicationNotifier;

    public ApplicationRegistrar(
        IJobApplicationRepository jobApplicationRepository,
        IJobRepository jobRepository,
        IJobMasterRepository jobMasterRepository,
        IDatabaseLock databaseLock,
        IApplicationNotifier applicationNotifier)
    {
        _jobApplicationRepository = jobApplicationRepository;
        _jobRepository = jobRepository;
        _jobMasterRepository = jobMasterRepository;
        _databaseLock = databaseLock;
        _applicationNotifier = applicationNotifier;
    }

    public async Task<Job> GetOpenJobAsync(int jobId, CancellationToken ct) =>
        await _jobRepository.GetActiveAsync(jobId, ct) is { } job && job.AcceptsApplications(IndiaTime.Today())
            ? job
            : throw AppException.BadRequest("This job is no longer open.");

    public async Task RegisterAsync(JobApplication application, Job? job, CancellationToken ct)
    {
        var statuses = await _jobMasterRepository.ListAsync([JobMasterKind.ApplicationStatus], ct);
        if (statuses.FirstOrDefault() is { } firstStatus)
        {
            application.StartAt(firstStatus.Name);
        }

        if (job is null)
        {
            await _jobApplicationRepository.AddAsync(application, ct);
        }
        else
        {
            await _databaseLock.RunAloneAsync($"applications of job {job.JobId}", () => AddFirstAsync(application, job, ct), ct);
        }
        await _applicationNotifier.ReceivedAsync(application, job?.Title ?? application.RoleTitle, ct);
    }

    private async Task AddFirstAsync(JobApplication application, Job job, CancellationToken ct)
    {
        if (await _jobApplicationRepository.ExistsForJobAsync(job.JobId, application.Email, application.CandidateId, ct))
        {
            throw AppException.Conflict("You have already applied for this job.");
        }
        await _jobApplicationRepository.AddAsync(application, ct);
    }
}
