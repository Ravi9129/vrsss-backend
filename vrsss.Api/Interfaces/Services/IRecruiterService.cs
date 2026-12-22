using vrsss.Api.DTOs.Users;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Services;

/// <summary>The team members who are responsible for jobs and candidates.</summary>
public interface IRecruiterService
{
    /// <summary>Active team members for the dropdowns.</summary>
    Task<List<TeamOptionDto>> ListAsync(CancellationToken ct);

    /// <summary>Throws when the id belongs to nobody who can sign in. Empty is allowed.</summary>
    Task EnsureExistsAsync(int? recruiterId, CancellationToken ct);

    /// <summary>Email of the recruiter of the application or of its job; null without one.</summary>
    Task<string?> FindEmailAsync(JobApplication application, CancellationToken ct);
}
