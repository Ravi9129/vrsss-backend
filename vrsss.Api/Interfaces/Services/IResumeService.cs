namespace vrsss.Api.Interfaces.Services;

/// <summary>The rules for resume files.</summary>
public interface IResumeService
{
    /// <summary>Checks the type and size, then returns the file.</summary>
    Task<byte[]> ReadAsync(IFormFile file, CancellationToken ct);
    string GetContentType(string fileName);
}
