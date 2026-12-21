using vrsss.Api.DTOs.Cities;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class CityService : ICityService
{
    private readonly ICityRepository _cities;

    public CityService(ICityRepository cities)
    {
        _cities = cities;
    }

    public async Task<List<CityDto>> ListAsync(CancellationToken ct) =>
        (await _cities.ListAsync(ct)).ConvertAll(city => city.ToDto());

    public async Task<CityDto> AddAsync(AddCityDto dto, CancellationToken ct)
    {
        var name = dto.Name.Trim();
        var city = await _cities.GetByNameAsync(name, ct);
        if (city is null)
        {
            city = new City { Name = name };
            await _cities.AddAsync(city, ct);
        }
        return city.ToDto();
    }
}
