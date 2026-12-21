using vrsss.Application.Common.Exceptions;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.External;
using vrsss.Application.Interfaces.Factories;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;

namespace vrsss.Application.Services;

public class ApplicationService(
    IApplicationRepository applications,
    IJobRepository jobs,
    ICityRepository cities,
    IUnitOfWork unitOfWork,
    IResumeStorage storage,
    IApplicationFactory factory) : IApplicationService
{
    private static readonly string[] ResumeTypes = [".pdf", ".doc", ".docx"];

    public async Task<List<ApplicationDto>> ListAsync(CancellationToken ct) =>
        (await applications.ListAsync(ct)).ConvertAll(ApplicationDto.From);

    public async Task SubmitAsync(SubmitApplicationDto dto, CancellationToken ct)
    {
        var extension = Path.GetExtension(dto.ResumeName).ToLowerInvariant();
        if (!ResumeTypes.Contains(extension))
        {
            throw AppException.BadRequest("Please upload a PDF or Word document.");
        }
        if (!await cities.ExistsAsync(dto.CityId, ct))
        {
            throw AppException.BadRequest("Select a location from the list.");
        }

        var jobId = await FindJobIdAsync(dto.JobCode, ct);
        var resumeFile = await storage.SaveAsync(dto.Resume, extension, ct);
        applications.Add(factory.Create(dto, jobId, resumeFile));
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<int?> FindJobIdAsync(string? code, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return null;
        }

        var job = Job.IdFromCode(code.Trim()) is { } id ? await jobs.GetActiveAsync(id, ct) : null;
        return job?.Id ?? throw AppException.BadRequest("This job is no longer open.");
    }
}
