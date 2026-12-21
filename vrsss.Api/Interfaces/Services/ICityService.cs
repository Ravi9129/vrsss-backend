using vrsss.Api.DTOs.Cities;

namespace vrsss.Api.Interfaces.Services;

public interface ICityService
{
    Task<List<CityDto>> ListAsync(CancellationToken ct);

    /// <summary>Returns the existing city when the name is already there.</summary>
    Task<CityDto> AddAsync(AddCityDto dto, CancellationToken ct);
}
