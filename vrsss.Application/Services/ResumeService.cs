using vrsss.Application.Common.Exceptions;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;

namespace vrsss.Application.Services;

public class ResumeService : IResumeService
{
    private static readonly Dictionary<string, string> ContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = "application/pdf",
        [".doc"] = "application/msword",
        [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
    };

    public async Task<byte[]> ReadAsync(string fileName, Stream content, CancellationToken ct)
    {
        if (!ContentTypes.ContainsKey(Path.GetExtension(fileName)))
        {
            throw AppException.BadRequest("Please upload a PDF or Word document.");
        }
        if (content.Length is 0 or > Resume.MaxBytes)
        {
            throw AppException.BadRequest("Resume must be smaller than 5 MB and not empty.");
        }

        var file = new byte[content.Length];
        await content.ReadExactlyAsync(file, ct);
        return file;
    }

    public string GetContentType(string fileName) => ContentTypes[Path.GetExtension(fileName)];
}
