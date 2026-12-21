using vrsss.Api.DTOs.Cities;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

public class CityFactory : ICityFactory
{
    public City Create(SaveCityDto dto) => new() { Name = dto.Name.Trim() };

    public void Apply(City city, SaveCityDto dto) => city.Name = dto.Name.Trim();
}
