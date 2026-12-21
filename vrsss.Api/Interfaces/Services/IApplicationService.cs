using vrsss.Api.DTOs.Applications;

namespace vrsss.Api.Interfaces.Services;

public interface IApplicationService
{
    Task<List<ApplicationDto>> ListAsync(CancellationToken ct);
    Task<ResumeFileDto> GetResumeAsync(int id, CancellationToken ct);
    Task SubmitAsync(SubmitApplicationDto dto, CancellationToken ct);
}
