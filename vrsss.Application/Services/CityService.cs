using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;

namespace vrsss.Application.Services;

public class CityService(ICityRepository cities, IUnitOfWork unitOfWork) : ICityService
{
    public async Task<List<CityDto>> ListAsync(CancellationToken ct) =>
        (await cities.ListAsync(ct)).ConvertAll(CityDto.From);

    public async Task<CityDto> AddAsync(AddCityDto dto, CancellationToken ct)
    {
        var name = dto.Name.Trim();
        var city = await cities.GetByNameAsync(name, ct);
        if (city is null)
        {
            city = new City { Name = name };
            cities.Add(city);
            await unitOfWork.SaveChangesAsync(ct);
        }
        return CityDto.From(city);
    }
}
