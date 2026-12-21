using vrsss.Application.Common.Exceptions;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.Factories;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;

namespace vrsss.Application.Services;

public class ApplicationService : IApplicationService
{
    private static readonly Dictionary<string, string> ResumeTypes = new()
    {
        [".pdf"] = "application/pdf",
        [".doc"] = "application/msword",
        [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
    };

    private readonly IApplicationRepository _applications;
    private readonly IJobRepository _jobs;
    private readonly ICityRepository _cities;
    private readonly IApplicationFactory _factory;

    public ApplicationService(
        IApplicationRepository applications,
        IJobRepository jobs,
        ICityRepository cities,
        IApplicationFactory factory)
    {
        _applications = applications;
        _jobs = jobs;
        _cities = cities;
        _factory = factory;
    }

    public async Task<List<ApplicationDto>> ListAsync(CancellationToken ct) =>
        (await _applications.ListAsync(ct)).ConvertAll(ApplicationDto.From);

    public async Task<ResumeFileDto> GetResumeAsync(int id, CancellationToken ct)
    {
        var application = await _applications.GetWithResumeAsync(id, ct);
        if (application?.Resume is not { } resume)
        {
            throw AppException.NotFound("This resume no longer exists.");
        }
        return new ResumeFileDto(
            application.ResumeName, ResumeTypes[GetExtension(application.ResumeName)], resume.Content);
    }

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

        if (!ResumeTypes.ContainsKey(GetExtension(dto.ResumeName)))
        {
            throw AppException.BadRequest("Please upload a PDF or Word document.");
        }
        if (!await _cities.ExistsAsync(dto.CityId, ct))
        {
            throw AppException.BadRequest("Select a location from the list.");
        }

        var jobId = await FindJobIdAsync(dto.JobCode, ct);
        var resume = new byte[dto.Resume.Length];
        await dto.Resume.ReadExactlyAsync(resume, ct);
        await _applications.AddAsync(_factory.Create(dto, jobId, resume), ct);
    }

    private static string GetExtension(string fileName) => Path.GetExtension(fileName).ToLowerInvariant();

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
