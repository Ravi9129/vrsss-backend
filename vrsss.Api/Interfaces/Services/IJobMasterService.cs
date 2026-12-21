using vrsss.Api.DTOs.JobMasters;

namespace vrsss.Api.Interfaces.Services;

public interface IJobMasterService
{
    Task<List<JobMasterDto>> ListAsync(CancellationToken ct);

    /// <summary>Only the dropdowns of the forms that visitors fill in.</summary>
    Task<List<JobMasterDto>> ListPublicAsync(CancellationToken ct);

    /// <summary>Returns the existing value when the name is already there.</summary>
    Task<JobMasterDto> AddAsync(AddJobMasterDto dto, CancellationToken ct);
    Task RenameAsync(int jobMasterId, RenameJobMasterDto dto, CancellationToken ct);
    Task DeleteAsync(int jobMasterId, CancellationToken ct);
}
