using vrsss.Api.DTOs.Cities;

namespace vrsss.Api.Interfaces.Services;

public interface ICityService
{
    Task<List<CityDto>> ListAsync(CancellationToken ct);

    /// <summary>Returns the existing city when the name is already there.</summary>
    Task<CityDto> AddAsync(SaveCityDto dto, CancellationToken ct);

    /// <summary>Also shows the new name on the jobs and applications of this city.</summary>
    Task RenameAsync(int cityId, SaveCityDto dto, CancellationToken ct);

    /// <summary>Refused while a job or an application uses the city.</summary>
    Task DeleteAsync(int cityId, CancellationToken ct);
}
