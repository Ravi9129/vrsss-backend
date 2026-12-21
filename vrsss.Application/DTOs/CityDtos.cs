using System.ComponentModel.DataAnnotations;
using vrsss.Domain.Entities;

namespace vrsss.Application.DTOs;

public record AddCityDto([Required, MaxLength(100)] string Name);

public record CityDto(int Id, string Name)
{
    public static CityDto From(City city) => new(city.Id, city.Name);
}
