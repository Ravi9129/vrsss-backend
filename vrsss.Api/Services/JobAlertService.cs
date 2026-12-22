using vrsss.Api.Common.Models;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class JobAlertService : IJobAlertService
{
    private static readonly char[] Separators = [',', ';', '/', '|', '\n'];

    private readonly ICandidateRepository _candidateRepository;
    private readonly IJobRepository _jobRepository;
    private readonly IEmailFactory _emailFactory;
    private readonly IEmailMessageRepository _emailMessageRepository;

    public JobAlertService(
        ICandidateRepository candidateRepository,
        IJobRepository jobRepository,
        IEmailFactory emailFactory,
        IEmailMessageRepository emailMessageRepository)
    {
        _candidateRepository = candidateRepository;
        _jobRepository = jobRepository;
        _emailFactory = emailFactory;
        _emailMessageRepository = emailMessageRepository;
    }

    public async Task SendAsync(Job job, CancellationToken ct)
    {
        if (job.AlertsSentAt is not null || !job.AcceptsApplications(IndiaTime.Today()))
        {
            return;
        }
        // Marked first: a missed alert is better than the same alert twice.
        job.AlertsSentAt = DateTimeOffset.UtcNow;
        await _jobRepository.UpdateAsync(job, ct);

        var jobSkills = ToSkills(job.Skills);
        var emails = (await _candidateRepository.ListWantingAlertsAsync(ct))
            .Where(candidate => ToSkills($"{candidate.PrimarySkills},{candidate.SecondarySkills}").Overlaps(jobSkills))
            .Select(candidate => _emailFactory.NewJob(job, candidate))
            .ToList();
        await _emailMessageRepository.AddAsync(emails, ct);
    }

    /// <summary>"Java, Spring Boot" becomes the skills "java" and "spring boot".</summary>
    private static HashSet<string> ToSkills(string text) =>
        text.Split(Separators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(skill => skill.ToLowerInvariant()).ToHashSet();
}
