using vrsss.Api.Common.Exceptions;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class SavedJobService : ISavedJobService
{
    private readonly ISavedJobRepository _savedJobRepository;
    private readonly IJobRepository _jobRepository;

    public SavedJobService(ISavedJobRepository savedJobRepository, IJobRepository jobRepository)
    {
        _savedJobRepository = savedJobRepository;
        _jobRepository = jobRepository;
    }

    public async Task<List<SavedJobDto>> ListAsync(int candidateId, CancellationToken ct)
    {
        var today = IndiaTime.Today();
        return (await _savedJobRepository.ListAsync(candidateId, ct)).ConvertAll(saved => new SavedJobDto
        {
            Job = saved.Job.ToPublicDto(), IsOpen = saved.Job.AcceptsApplications(today), SavedAt = saved.CreatedAt
        });
    }

    public async Task SaveAsync(int candidateId, int jobId, CancellationToken ct)
    {
        if (await _savedJobRepository.ExistsAsync(candidateId, jobId, ct))
        {
            return;
        }
        if (await _jobRepository.GetActiveAsync(jobId, ct) is not { } job || !job.AcceptsApplications(IndiaTime.Today()))
        {
            throw AppException.NotFound("This job is no longer open.");
        }
        await _savedJobRepository.AddAsync(new SavedJob { CandidateId = candidateId, JobId = jobId }, ct);
    }

    public Task RemoveAsync(int candidateId, int jobId, CancellationToken ct) =>
        _savedJobRepository.DeleteAsync(candidateId, jobId, ct);
}
