using vrsss.Application.DTOs.Cities;
using vrsss.Domain.Entities;

namespace vrsss.Application.Mappings;

public static class CityMappings
{
    public static CityDto ToDto(this City city) => new()
    {
        Id = city.Id,
        Name = city.Name
    };
}
