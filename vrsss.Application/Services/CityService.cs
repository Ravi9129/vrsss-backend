using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;

namespace vrsss.Application.Services;

public class CityService : ICityService
{
    private readonly ICityRepository _cities;

    public CityService(ICityRepository cities)
    {
        _cities = cities;
    }

    public async Task<List<CityDto>> ListAsync(CancellationToken ct) =>
        (await _cities.ListAsync(ct)).ConvertAll(CityDto.From);

    public async Task<CityDto> AddAsync(AddCityDto dto, CancellationToken ct)
    {
        var name = dto.Name.Trim();
        var city = await _cities.GetByNameAsync(name, ct);
        if (city is null)
        {
            city = new City { Name = name };
            await _cities.AddAsync(city, ct);
        }
        return CityDto.From(city);
    }
}
