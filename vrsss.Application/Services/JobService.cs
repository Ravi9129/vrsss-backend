using vrsss.Application.Common.Exceptions;
using vrsss.Application.DTOs.Jobs;
using vrsss.Application.Interfaces.Factories;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Application.Mappings;
using vrsss.Domain.Entities;

namespace vrsss.Application.Services;

public class JobService : IJobService
{
    private readonly IJobRepository _jobs;
    private readonly ICityRepository _cities;
    private readonly IJobFactory _factory;

    public JobService(IJobRepository jobs, ICityRepository cities, IJobFactory factory)
    {
        _jobs = jobs;
        _cities = cities;
        _factory = factory;
    }

    public async Task<List<JobDto>> ListAsync(CancellationToken ct) =>
        (await _jobs.ListActiveAsync(ct)).ConvertAll(job => job.ToDto());

    public async Task CreateAsync(SaveJobDto dto, CancellationToken ct)
    {
        await EnsureCityExistsAsync(dto.CityId, ct);
        await _jobs.AddAsync(_factory.Create(dto), ct);
    }

    public async Task UpdateAsync(int id, SaveJobDto dto, CancellationToken ct)
    {
        var job = await GetAsync(id, ct);
        await EnsureCityExistsAsync(dto.CityId, ct);
        _factory.Apply(job, dto);
        await _jobs.UpdateAsync(job, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var job = await GetAsync(id, ct);
        job.IsActive = false;
        await _jobs.UpdateAsync(job, ct);
    }

    private async Task<Job> GetAsync(int id, CancellationToken ct) =>
        await _jobs.GetActiveAsync(id, ct) ?? throw AppException.NotFound("This job no longer exists.");

    private async Task EnsureCityExistsAsync(int cityId, CancellationToken ct)
    {
        if (!await _cities.ExistsAsync(cityId, ct))
        {
            throw AppException.BadRequest("Select a work location from the list.");
        }
    }
}
