using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Repositories;

public interface IPasswordResetRepository
{
    /// <summary>Stores the request; earlier links of the same account stop working.</summary>
    Task ReplaceAsync(PasswordReset reset, CancellationToken ct);

    /// <summary>Returns the request and deletes it, so a link works once. Null when it is unknown or too old.</summary>
    Task<PasswordReset?> TakeAsync(string tokenHash, CancellationToken ct);
}
