using vrsss.Api.DTOs.Cities;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface ICityFactory
{
    City Create(SaveCityDto dto);
    void Apply(City city, SaveCityDto dto);
}
