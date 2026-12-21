using vrsss.Application.Common.Exceptions;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.External;
using vrsss.Application.Interfaces.Factories;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;

namespace vrsss.Application.Services;

public class ApplicationService : IApplicationService
{
    private static readonly string[] ResumeTypes = [".pdf", ".doc", ".docx"];

    private readonly IApplicationRepository _applications;
    private readonly IJobRepository _jobs;
    private readonly ICityRepository _cities;
    private readonly IResumeStorage _storage;
    private readonly IApplicationFactory _factory;

    public ApplicationService(
        IApplicationRepository applications,
        IJobRepository jobs,
        ICityRepository cities,
        IResumeStorage storage,
        IApplicationFactory factory)
    {
        _applications = applications;
        _jobs = jobs;
        _cities = cities;
        _storage = storage;
        _factory = factory;
    }

    public async Task<List<ApplicationDto>> ListAsync(CancellationToken ct) =>
        (await _applications.ListAsync(ct)).ConvertAll(ApplicationDto.From);

    public async Task SubmitAsync(SubmitApplicationDto dto, CancellationToken ct)
    {
        // People never see this field, so a value means a bot filled the form.
        if (!string.IsNullOrEmpty(dto.BotCheck))
        {
            return;
        }
        if (dto.Resume.Length is 0 or > SubmitApplicationDto.MaxResumeBytes)
        {
            throw AppException.BadRequest("Resume must be smaller than 5 MB and not empty.");
        }

        var extension = Path.GetExtension(dto.ResumeName).ToLowerInvariant();
        if (!ResumeTypes.Contains(extension))
        {
            throw AppException.BadRequest("Please upload a PDF or Word document.");
        }
        if (!await _cities.ExistsAsync(dto.CityId, ct))
        {
            throw AppException.BadRequest("Select a location from the list.");
        }

        var jobId = await FindJobIdAsync(dto.JobCode, ct);
        var resumeFile = await _storage.SaveAsync(dto.Resume, extension, ct);
        await _applications.AddAsync(_factory.Create(dto, jobId, resumeFile), ct);
    }

    private async Task<int?> FindJobIdAsync(string? code, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return null;
        }

        var job = Job.IdFromCode(code.Trim()) is { } id ? await _jobs.GetActiveAsync(id, ct) : null;
        return job?.Id ?? throw AppException.BadRequest("This job is no longer open.");
    }
}
