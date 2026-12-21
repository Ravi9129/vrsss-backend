using vrsss.Api.DTOs.Cities;
using vrsss.Api.Entities;

namespace vrsss.Api.Mappings;

public static class CityMappings
{
    public static CityDto ToDto(this City city) => new()
    {
        Id = city.Id,
        Name = city.Name
    };
}
