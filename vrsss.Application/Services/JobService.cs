using vrsss.Application.Common.Exceptions;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.Factories;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;

namespace vrsss.Application.Services;

public class JobService(
    IJobRepository jobs,
    ICityRepository cities,
    IJobFactory factory) : IJobService
{
    public async Task<List<JobDto>> ListAsync(CancellationToken ct) =>
        (await jobs.ListActiveAsync(ct)).ConvertAll(JobDto.From);

    public async Task CreateAsync(SaveJobDto dto, CancellationToken ct)
    {
        await EnsureCityExistsAsync(dto.CityId, ct);
        await jobs.AddAsync(factory.Create(dto), ct);
    }

    public async Task UpdateAsync(int id, SaveJobDto dto, CancellationToken ct)
    {
        var job = await GetAsync(id, ct);
        await EnsureCityExistsAsync(dto.CityId, ct);
        factory.Apply(job, dto);
        await jobs.UpdateAsync(job, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var job = await GetAsync(id, ct);
        job.IsActive = false;
        await jobs.UpdateAsync(job, ct);
    }

    private async Task<Job> GetAsync(int id, CancellationToken ct) =>
        await jobs.GetActiveAsync(id, ct) ?? throw AppException.NotFound("This job no longer exists.");

    private async Task EnsureCityExistsAsync(int cityId, CancellationToken ct)
    {
        if (!await cities.ExistsAsync(cityId, ct))
        {
            throw AppException.BadRequest("Select a work location from the list.");
        }
    }
}
