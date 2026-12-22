using Microsoft.AspNetCore.SignalR;
using vrsss.Api.Hubs;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class LiveUpdateService : ILiveUpdateService
{
    private readonly IHubContext<LiveHub> _hub;
    private readonly ILogger<LiveUpdateService> _logger;

    public LiveUpdateService(IHubContext<LiveHub> hub, ILogger<LiveUpdateService> logger)
    {
        _hub = hub;
        _logger = logger;
    }

    public Task NotifyTeamAsync(string topic) => SendAsync(LiveHub.TeamGroup, topic);

    public Task NotifyCandidateAsync(int? candidateId, string topic) =>
        candidateId is { } id ? SendAsync(LiveHub.CandidateGroup(id), topic) : Task.CompletedTask;

    private async Task SendAsync(string group, string topic)
    {
        try
        {
            await _hub.Clients.Group(group).SendAsync(LiveHub.ChangedEvent, topic);
        }
        catch (Exception error)
        {
            // The change itself is saved; a page that missed the news shows it on the next load.
            _logger.LogWarning(error, "The live update {Topic} was not sent", topic);
        }
    }
}
