using vrsss.Application.Interfaces.External;


namespace vrsss.Infrastructure.Services;

public class LocalResumeStorage(string folder) : IResumeStorage
{
    public async Task<string> SaveAsync(Stream content, string extension, CancellationToken ct)
    {
        Directory.CreateDirectory(folder);
        var name = $"{Guid.NewGuid():N}{extension}";
        await using var file = File.Create(Path.Combine(folder, name));
        await content.CopyToAsync(file, ct);
        return name;
    }
}
