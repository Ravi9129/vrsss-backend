namespace vrsss.Application.Interfaces.Services;

/// <summary>The rules for resume files.</summary>
public interface IResumeService
{
    /// <summary>Checks the type and size, then returns the file.</summary>
    Task<byte[]> ReadAsync(string fileName, Stream content, CancellationToken ct);
    string GetContentType(string fileName);
}
