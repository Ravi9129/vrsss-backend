using vrsss.Application.DTOs.Applications;

namespace vrsss.Application.Interfaces.Services;

public interface IApplicationService
{
    Task<List<ApplicationDto>> ListAsync(CancellationToken ct);
    Task<ResumeFileDto> GetResumeAsync(int id, CancellationToken ct);
    Task SubmitAsync(SubmitApplicationDto dto, CancellationToken ct);
}
