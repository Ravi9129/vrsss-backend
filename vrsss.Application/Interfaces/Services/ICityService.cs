using vrsss.Application.DTOs.Cities;

namespace vrsss.Application.Interfaces.Services;

public interface ICityService
{
    Task<List<CityDto>> ListAsync(CancellationToken ct);

    /// <summary>Returns the existing city when the name is already there.</summary>
    Task<CityDto> AddAsync(AddCityDto dto, CancellationToken ct);
}
