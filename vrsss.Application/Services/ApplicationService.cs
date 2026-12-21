using vrsss.Application.Common.Exceptions;
using vrsss.Application.DTOs.Applications;
using vrsss.Application.Interfaces.Factories;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Application.Mappings;
using vrsss.Domain.Entities;

namespace vrsss.Application.Services;

public class ApplicationService : IApplicationService
{
    private readonly IApplicationRepository _applications;
    private readonly IJobRepository _jobs;
    private readonly ICityRepository _cities;
    private readonly IResumeService _resumes;
    private readonly IApplicationFactory _factory;

    public ApplicationService(
        IApplicationRepository applications,
        IJobRepository jobs,
        ICityRepository cities,
        IResumeService resumes,
        IApplicationFactory factory)
    {
        _applications = applications;
        _jobs = jobs;
        _cities = cities;
        _resumes = resumes;
        _factory = factory;
    }

    public async Task<List<ApplicationDto>> ListAsync(CancellationToken ct) =>
        (await _applications.ListAsync(ct)).ConvertAll(application => application.ToDto());

    public async Task<ResumeFileDto> GetResumeAsync(int id, CancellationToken ct)
    {
        var application = await _applications.GetWithResumeAsync(id, ct);
        if (application?.Resume is not { } resume)
        {
            throw AppException.NotFound("This resume no longer exists.");
        }
        return new ResumeFileDto
        {
            FileName = application.ResumeName,
            ContentType = _resumes.GetContentType(application.ResumeName),
            Content = resume.Content
        };
    }

    public async Task SubmitAsync(SubmitApplicationDto dto, CancellationToken ct)
    {
        // People never see this field, so a value means a bot filled the form.
        if (!string.IsNullOrEmpty(dto.BotCheck))
        {
            return;
        }

        if (!await _cities.ExistsAsync(dto.CityId, ct))
        {
            throw AppException.BadRequest("Select a location from the list.");
        }

        var jobId = await FindJobIdAsync(dto.JobCode, ct);
        var resume = await _resumes.ReadAsync(dto.ResumeName, dto.Resume, ct);
        await _applications.AddAsync(_factory.Create(dto, jobId, resume), ct);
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
