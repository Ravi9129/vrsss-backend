using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Meetings;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Hubs;

/// <summary>
/// The video room of an interview. Sound and picture go directly between the browsers;
/// this hub only introduces them to each other and passes on the chat.
/// The secret code of the link opens the room, so a candidate needs no account.
/// </summary>
[AllowAnonymous]
public class MeetingHub : Hub
{
    public const string Path = "/hubs/meeting";

    /// <summary>Room for the connection details of a browser with several cameras.</summary>
    public const int MaxMessageBytes = 128 * 1024;
    private const int MaxChatLength = 1000;

    private readonly IMeetingService _meetingService;
    private readonly IMeetingRoomService _meetingRoomService;

    public MeetingHub(IMeetingService meetingService, IMeetingRoomService meetingRoomService)
    {
        _meetingService = meetingService;
        _meetingRoomService = meetingRoomService;
    }

    /// <summary>Enters the room and returns the people who are already there.</summary>
    public async Task<List<MeetingParticipantDto>> Join(string meetingCode, string name)
    {
        try
        {
            var others = await _meetingService.JoinAsync(meetingCode, name, Context.ConnectionId, Context.User, CancellationToken.None);
            await Groups.AddToGroupAsync(Context.ConnectionId, meetingCode);
            await Clients.OthersInGroup(meetingCode)
                .SendAsync("participantJoined", _meetingRoomService.Find(Context.ConnectionId)!.Participant);
            return others;
        }
        catch (AppException error)
        {
            throw new HubException(error.Message);
        }
    }

    /// <summary>Passes the connection details of one browser to another one in the same room.</summary>
    public Task Signal(string toConnectionId, string payload)
    {
        var from = _meetingRoomService.Find(Context.ConnectionId);
        var to = _meetingRoomService.Find(toConnectionId);
        return from is not null && to?.MeetingCode == from.MeetingCode
            ? Clients.Client(toConnectionId).SendAsync("signal", Context.ConnectionId, payload)
            : Task.CompletedTask;
    }

    public Task SendChat(string text)
    {
        var from = _meetingRoomService.Find(Context.ConnectionId);
        var message = text.Trim();
        return from is null || message.Length is 0 or > MaxChatLength
            ? Task.CompletedTask
            : Clients.Group(from.MeetingCode).SendAsync("chat", from.Participant, message);
    }

    public Task Leave() => LeaveRoomAsync();

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await LeaveRoomAsync();
        await base.OnDisconnectedAsync(exception);
    }

    private async Task LeaveRoomAsync()
    {
        if (await _meetingService.LeaveAsync(Context.ConnectionId, CancellationToken.None) is { } member)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, member.MeetingCode);
            await Clients.Group(member.MeetingCode).SendAsync("participantLeft", Context.ConnectionId);
        }
    }
}
