using vrsss.Api.Common.Constants;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class ApplicationNotifier : IApplicationNotifier
{
    private readonly IEmailFactory _emailFactory;
    private readonly IEmailMessageRepository _emailMessageRepository;
    private readonly ILiveUpdateService _liveUpdateService;

    public ApplicationNotifier(
        IEmailFactory emailFactory, IEmailMessageRepository emailMessageRepository, ILiveUpdateService liveUpdateService)
    {
        _emailFactory = emailFactory;
        _emailMessageRepository = emailMessageRepository;
        _liveUpdateService = liveUpdateService;
    }

    public async Task ReceivedAsync(JobApplication application, string jobTitle, CancellationToken ct)
    {
        await _emailMessageRepository.AddAsync([_emailFactory.ApplicationReceived(application, jobTitle)], ct);
        await TellPagesAsync(application);
    }

    public async Task StatusChangedAsync(JobApplication application, CancellationToken ct)
    {
        var jobTitle = application.Job?.Title ?? application.RoleTitle;
        await _emailMessageRepository.AddAsync([_emailFactory.StatusChanged(application, jobTitle)], ct);
        await TellPagesAsync(application);
    }

    public async Task WithdrawnAsync(JobApplication application, CancellationToken ct)
    {
        await TellPagesAsync(application);
        await _liveUpdateService.NotifyTeamAsync(LiveTopics.Interviews);
        await _liveUpdateService.NotifyTeamAsync(LiveTopics.Offers);
    }

    private async Task TellPagesAsync(JobApplication application)
    {
        await _liveUpdateService.NotifyTeamAsync(LiveTopics.Applications);
        await _liveUpdateService.NotifyCandidateAsync(application.CandidateId, LiveTopics.Applications);
    }
}
