using vrsss.Api.Common.Exceptions;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class ResumeService : IResumeService
{
    private static readonly Dictionary<string, string> ContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = "application/pdf",
        [".doc"] = "application/msword",
        [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
    };

    public async Task<byte[]> ReadAsync(IFormFile file, CancellationToken ct)
    {
        if (!ContentTypes.ContainsKey(Path.GetExtension(file.FileName)))
        {
            throw AppException.BadRequest("Please upload a PDF or Word document.");
        }
        if (file.FileName.Length > Resume.MaxNameLength)
        {
            throw AppException.BadRequest("The file name of the resume is too long.");
        }
        if (file.Length is 0 or > Resume.MaxBytes)
        {
            throw AppException.BadRequest("Resume must be smaller than 5 MB and not empty.");
        }

        var content = new byte[file.Length];
        await using var stream = file.OpenReadStream();
        await stream.ReadExactlyAsync(content, ct);
        return content;
    }

    public string GetContentType(string fileName) => ContentTypes[Path.GetExtension(fileName)];
}
