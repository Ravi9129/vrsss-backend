namespace vrsss.Api.DTOs.Meetings;

public class MeetingParticipantDto
{
    public string ConnectionId { get; set; } = "";
    public string Name { get; set; } = "";

    /// <summary>True only for a signed-in team member, so nobody else can pose as VRSSS.</summary>
    public bool IsTeam { get; set; }
}
