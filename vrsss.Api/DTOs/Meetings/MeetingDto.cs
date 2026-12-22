namespace vrsss.Api.DTOs.Meetings;

/// <summary>What a person with the link sees before joining.</summary>
public class MeetingDto
{
    public string Round { get; set; } = "";
    public string JobTitle { get; set; } = "";
    public DateTimeOffset ScheduledAt { get; set; }
    public int DurationMinutes { get; set; }

    /// <summary>From when until when people can join.</summary>
    public DateTimeOffset OpensAt { get; set; }
    public DateTimeOffset ClosesAt { get; set; }
    public bool IsCancelled { get; set; }
    public List<IceServerDto> IceServers { get; set; } = [];
}
