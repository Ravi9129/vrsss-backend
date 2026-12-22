using vrsss.Api.DTOs.MyWork;

namespace vrsss.Api.Interfaces.Services;

public interface IMyWorkService
{
    /// <summary>A part stays empty when the user may not open its page.</summary>
    Task<MyWorkDto> GetAsync(int userId, CancellationToken ct);
}
