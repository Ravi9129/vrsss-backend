using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using vrsss.Api.Common.Constants;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Hubs;

/// <summary>The open connection of a signed-in page. It only receives.</summary>
[Authorize(Policy = AuthPolicies.AnyAccount)]
public class LiveHub : Hub
{
    public const string Path = "/hubs/live";
    public const string ChangedEvent = "changed";
    public const string TeamGroup = "team";

    private readonly IUserSessionService _userSessionService;
    private readonly ICandidateRepository _candidateRepository;

    public LiveHub(IUserSessionService userSessionService, ICandidateRepository candidateRepository)
    {
        _userSessionService = userSessionService;
        _candidateRepository = candidateRepository;
    }

    public static string CandidateGroup(int candidateId) => $"candidate-{candidateId}";

    public override async Task OnConnectedAsync()
    {
        var group = await FindGroupAsync(Context.User!, Context.ConnectionAborted);
        if (group is null)
        {
            Context.Abort();
            return;
        }
        await Groups.AddToGroupAsync(Context.ConnectionId, group);
        await base.OnConnectedAsync();
    }

    private async Task<string?> FindGroupAsync(ClaimsPrincipal account, CancellationToken ct)
    {
        if (account.CandidateId() is { } candidateId)
        {
            return await _candidateRepository.GetActiveAsync(candidateId, ct) is null ? null : CandidateGroup(candidateId);
        }
        return await _userSessionService.GetUserAsync(account.UserId(), account.SessionId(), ct) is null ? null : TeamGroup;
    }
}
