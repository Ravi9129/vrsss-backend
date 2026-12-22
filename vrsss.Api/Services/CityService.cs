using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Cities;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class CityService : ICityService
{
    private readonly ICityRepository _cityRepository;
    private readonly ICityFactory _cityFactory;

    public CityService(ICityRepository cityRepository, ICityFactory cityFactory)
    {
        _cityRepository = cityRepository;
        _cityFactory = cityFactory;
    }

    public async Task<List<CityDto>> ListAsync(CancellationToken ct) =>
        (await _cityRepository.ListAsync(ct)).ConvertAll(city => city.ToDto());

    public async Task<CityDto> AddAsync(SaveCityDto dto, CancellationToken ct)
    {
        var city = _cityFactory.Create(dto);
        if (await _cityRepository.GetByNameAsync(city.Name, ct) is { } existing)
        {
            return existing.ToDto();
        }

        await _cityRepository.AddAsync(city, ct);
        return city.ToDto();
    }

    public async Task RenameAsync(int cityId, SaveCityDto dto, CancellationToken ct)
    {
        var city = await GetAsync(cityId, ct);
        _cityFactory.Apply(city, dto);
        if (await _cityRepository.GetByNameAsync(city.Name, ct) is { } existing && existing.CityId != cityId)
        {
            throw AppException.Conflict("This location is already in the list.");
        }
        await _cityRepository.UpdateAsync(city, ct);
    }

    public async Task DeleteAsync(int cityId, CancellationToken ct)
    {
        var city = await GetAsync(cityId, ct);
        if (await _cityRepository.IsUsedAsync(cityId, ct))
        {
            throw AppException.Conflict("A job, an application, a client or a candidate uses this location, so it cannot be deleted.");
        }
        await _cityRepository.DeleteAsync(city, ct);
    }

    private async Task<City> GetAsync(int cityId, CancellationToken ct) =>
        await _cityRepository.GetByIdAsync(cityId, ct) ?? throw AppException.NotFound("This location no longer exists.");
}
