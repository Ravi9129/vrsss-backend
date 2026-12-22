using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class CandidateResumeService : ICandidateResumeService
{
    private readonly ICandidateResumeRepository _candidateResumeRepository;
    private readonly IResumeService _resumeService;

    public CandidateResumeService(ICandidateResumeRepository candidateResumeRepository, IResumeService resumeService)
    {
        _candidateResumeRepository = candidateResumeRepository;
        _resumeService = resumeService;
    }

    public Task<CandidateResumeDto?> GetDetailsAsync(int candidateId, CancellationToken ct) =>
        _candidateResumeRepository.GetDetailsAsync(candidateId, ct);

    public async Task<ResumeFileDto> DownloadAsync(int candidateId, CancellationToken ct)
    {
        var resume = await _candidateResumeRepository.GetAsync(candidateId, ct)
            ?? throw AppException.NotFound("You have not saved a resume yet.");
        return new ResumeFileDto
        {
            FileName = resume.FileName, ContentType = _resumeService.GetContentType(resume.FileName), Content = resume.Content
        };
    }

    public async Task<CandidateResumeDto> SaveAsync(int candidateId, IFormFile file, CancellationToken ct)
    {
        var resume = new CandidateResume
        {
            CandidateId = candidateId, FileName = Path.GetFileName(file.FileName), Content = await _resumeService.ReadAsync(file, ct)
        };
        await _candidateResumeRepository.SaveAsync(resume, ct);
        return new CandidateResumeDto { FileName = resume.FileName, UpdatedAt = resume.UpdatedAt };
    }

    public Task DeleteAsync(int candidateId, CancellationToken ct) => _candidateResumeRepository.DeleteAsync(candidateId, ct);
}
