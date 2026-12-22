using vrsss.Api.Entities;
using vrsss.Api.Enums;

namespace vrsss.Api.Interfaces.Repositories;

public interface IJobMasterRepository
{
    /// <summary>In the order they were added.</summary>
    Task<List<JobMaster>> ListAsync(CancellationToken ct);

    /// <summary>The values of these dropdowns only, in the order they were added.</summary>
    Task<List<JobMaster>> ListAsync(IReadOnlyCollection<JobMasterKind> kinds, CancellationToken ct);

    /// <summary>Ignores upper and lower case.</summary>
    Task<JobMaster?> GetByNameAsync(JobMasterKind kind, string name, CancellationToken ct);

    Task<JobMaster?> GetByIdAsync(int jobMasterId, CancellationToken ct);
    Task AddAsync(JobMaster item, CancellationToken ct);
    Task UpdateAsync(JobMaster item, CancellationToken ct);

    /// <summary>Saves the new name and moves the applications that have the old one. History rows keep the old name.</summary>
    Task RenameApplicationStatusAsync(JobMaster item, string oldName, CancellationToken ct);
    Task DeleteAsync(JobMaster item, CancellationToken ct);
}
