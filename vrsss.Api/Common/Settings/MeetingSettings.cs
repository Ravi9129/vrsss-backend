using vrsss.Api.DTOs.Meetings;

namespace vrsss.Api.Common.Settings;

/// <summary>The video room, from "Meeting" in the settings.</summary>
public class MeetingSettings
{
    /// <summary>People can join a little early and talk a little longer.</summary>
    public static readonly TimeSpan OpensBefore = TimeSpan.FromMinutes(15);
    public static readonly TimeSpan ClosesAfter = TimeSpan.FromMinutes(60);

    public MeetingSettings(IConfiguration configuration)
    {
        IceServers = configuration.GetSection("Meeting:IceServers").Get<List<IceServerDto>>() ?? [];
    }

    public List<IceServerDto> IceServers { get; }
}
