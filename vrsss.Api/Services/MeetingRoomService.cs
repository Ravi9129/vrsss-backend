using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Meetings;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class MeetingRoomService : IMeetingRoomService
{
    /// <summary>Every browser sends its picture to every other one, so more people would be too much for a home connection.</summary>
    private const int MaxParticipants = 6;

    private readonly Lock _lock = new();
    private readonly Dictionary<string, MeetingRoomMember> _members = [];

    public List<MeetingParticipantDto>? TryAdd(MeetingRoomMember member)
    {
        lock (_lock)
        {
            var others = _members.Values
                .Where(other => other.MeetingCode == member.MeetingCode && other.Participant.ConnectionId != member.Participant.ConnectionId)
                .Select(other => other.Participant)
                .ToList();
            if (others.Count >= MaxParticipants)
            {
                return null;
            }
            _members[member.Participant.ConnectionId] = member;
            return others;
        }
    }

    public MeetingRoomMember? Find(string connectionId)
    {
        lock (_lock)
        {
            return _members.GetValueOrDefault(connectionId);
        }
    }

    public MeetingRoomMember? Remove(string connectionId)
    {
        lock (_lock)
        {
            return _members.Remove(connectionId, out var member) ? member : null;
        }
    }
}
