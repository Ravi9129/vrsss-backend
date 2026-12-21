namespace vrsss.Application.Interfaces.External;

public interface IResumeStorage
{
    /// <summary>Saves the file under a generated name and returns that name.</summary>
    Task<string> SaveAsync(Stream content, string extension, CancellationToken ct);
}
