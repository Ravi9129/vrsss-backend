using vrsss.Api.Common.Constants;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class InterviewNotifier : IInterviewNotifier
{
    private readonly IEmailFactory _emailFactory;
    private readonly IEmailMessageRepository _emailMessageRepository;
    private readonly IRecruiterService _recruiterService;
    private readonly ILiveUpdateService _liveUpdateService;

    public InterviewNotifier(
        IEmailFactory emailFactory,
        IEmailMessageRepository emailMessageRepository,
        IRecruiterService recruiterService,
        ILiveUpdateService liveUpdateService)
    {
        _emailFactory = emailFactory;
        _emailMessageRepository = emailMessageRepository;
        _recruiterService = recruiterService;
        _liveUpdateService = liveUpdateService;
    }

    public async Task ScheduledAsync(Interview interview, JobApplication application, bool isChange, CancellationToken ct)
    {
        await _emailMessageRepository.AddAsync(
            [_emailFactory.InterviewScheduled(interview, application, TitleOf(application), isChange)], ct);
        await ChangedAsync(application);
    }

    public async Task CancelledAsync(Interview interview, JobApplication application, CancellationToken ct)
    {
        await _emailMessageRepository.AddAsync([_emailFactory.InterviewCancelled(interview, application, TitleOf(application))], ct);
        await ChangedAsync(application);
    }

    public async Task ChangedAsync(JobApplication application)
    {
        await _liveUpdateService.NotifyTeamAsync(LiveTopics.Interviews);
        await _liveUpdateService.NotifyCandidateAsync(application.CandidateId, LiveTopics.Interviews);
    }

    public async Task AnsweredAsync(Interview interview, CancellationToken ct)
    {
        if (await _recruiterService.FindEmailAsync(interview.JobApplication, ct) is { } email)
        {
            await _emailMessageRepository.AddAsync([_emailFactory.InterviewAnswered(interview, email)], ct);
        }
        await ChangedAsync(interview.JobApplication);
    }

    private static string TitleOf(JobApplication application) => application.Job?.Title ?? application.RoleTitle;
}
