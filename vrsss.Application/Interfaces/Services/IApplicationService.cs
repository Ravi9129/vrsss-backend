using vrsss.Application.DTOs;

namespace vrsss.Application.Interfaces.Services;

public interface IApplicationService
{
    Task<List<ApplicationDto>> ListAsync(CancellationToken ct);
    Task SubmitAsync(SubmitApplicationDto dto, CancellationToken ct);
}
