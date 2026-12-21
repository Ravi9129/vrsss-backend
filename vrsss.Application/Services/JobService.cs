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
    IUnitOfWork unitOfWork,
    IJobFactory factory) : IJobService
{
    public async Task<List<JobDto>> ListAsync(CancellationToken ct) =>
        (await jobs.ListActiveAsync(ct)).ConvertAll(JobDto.From);

    public async Task CreateAsync(SaveJobDto dto, CancellationToken ct)
    {
        await EnsureCityExistsAsync(dto.CityId, ct);
        jobs.Add(factory.Create(dto));
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(int id, SaveJobDto dto, CancellationToken ct)
    {
        var job = await GetAsync(id, ct);
        await EnsureCityExistsAsync(dto.CityId, ct);
        factory.Apply(job, dto);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        (await GetAsync(id, ct)).IsActive = false;
        await unitOfWork.SaveChangesAsync(ct);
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
