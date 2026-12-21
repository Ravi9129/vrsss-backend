using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Jobs;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class JobService : IJobService
{
    private readonly IJobRepository _jobRepository;
    private readonly ICityRepository _cityRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IJobFactory _jobFactory;

    public JobService(
        IJobRepository jobRepository,
        ICityRepository cityRepository,
        IClientRepository clientRepository,
        IJobFactory jobFactory)
    {
        _jobRepository = jobRepository;
        _cityRepository = cityRepository;
        _clientRepository = clientRepository;
        _jobFactory = jobFactory;
    }

    public async Task<List<JobDto>> ListAsync(CancellationToken ct) =>
        (await _jobRepository.ListActiveAsync(ct)).ConvertAll(job => job.ToDto());

    public async Task CreateAsync(SaveJobDto dto, CancellationToken ct)
    {
        await EnsureCityExistsAsync(dto.CityId, ct);
        await EnsureClientExistsAsync(dto.ClientId, ct);
        await _jobRepository.AddAsync(_jobFactory.Create(dto), ct);
    }

    public async Task UpdateAsync(int jobId, SaveJobDto dto, CancellationToken ct)
    {
        var job = await GetAsync(jobId, ct);
        await EnsureCityExistsAsync(dto.CityId, ct);
        await EnsureClientExistsAsync(dto.ClientId, ct);
        _jobFactory.Apply(job, dto);
        await _jobRepository.UpdateAsync(job, ct);
    }

    public async Task DeleteAsync(int jobId, CancellationToken ct)
    {
        var job = await GetAsync(jobId, ct);
        job.IsActive = false;
        await _jobRepository.UpdateAsync(job, ct);
    }

    private async Task<Job> GetAsync(int jobId, CancellationToken ct) =>
        await _jobRepository.GetActiveAsync(jobId, ct) ?? throw AppException.NotFound("This job no longer exists.");

    private async Task EnsureCityExistsAsync(int cityId, CancellationToken ct)
    {
        if (!await _cityRepository.ExistsAsync(cityId, ct))
        {
            throw AppException.BadRequest("Select a work location from the list.");
        }
    }

    private async Task EnsureClientExistsAsync(int? clientId, CancellationToken ct)
    {
        if (clientId is { } id && !await _clientRepository.ExistsActiveAsync(id, ct))
        {
            throw AppException.BadRequest("Select a client from the list.");
        }
    }
}
