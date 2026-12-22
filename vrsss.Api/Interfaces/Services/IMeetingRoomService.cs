using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Meetings;

namespace vrsss.Api.Interfaces.Services;

/// <summary>Knows who is in which video room right now. Kept in memory: a restart ends the calls anyway.</summary>
public interface IMeetingRoomService
{
    /// <summary>Adds the member and returns the others. Null when the room is full.</summary>
    List<MeetingParticipantDto>? TryAdd(MeetingRoomMember member);
    MeetingRoomMember? Find(string connectionId);
    MeetingRoomMember? Remove(string connectionId);
}
