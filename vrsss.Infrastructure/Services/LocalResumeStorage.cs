using vrsss.Application.Interfaces.External;


namespace vrsss.Infrastructure.Services;

public class LocalResumeStorage : IResumeStorage
{
    private readonly string _folder;

    public LocalResumeStorage(string folder)
    {
        _folder = folder;
    }

    public async Task<string> SaveAsync(Stream content, string extension, CancellationToken ct)
    {
        Directory.CreateDirectory(_folder);
        var name = $"{Guid.NewGuid():N}{extension}";
        await using var file = File.Create(Path.Combine(_folder, name));
        await content.CopyToAsync(file, ct);
        return name;
    }
}
