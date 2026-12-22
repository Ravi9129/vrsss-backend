namespace vrsss.Api.Interfaces.Data;

public interface IDatabaseLock
{
    /// <summary>
    /// Runs a check and the save that depends on it while no other request with this key does the same,
    /// so two requests at the same moment never both pass the check.
    /// </summary>
    Task RunAloneAsync(string key, Func<Task> work, CancellationToken ct);
}
