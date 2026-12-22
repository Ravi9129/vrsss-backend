using vrsss.Api.Common.Settings;
using vrsss.Api.Hubs;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Services;

namespace vrsss.Api.Extensions;

public static class LiveExtensions
{
    /// <summary>Live updates and the video room.</summary>
    public static IServiceCollection AddLive(this IServiceCollection services)
    {
        services.AddSignalR(options => options.MaximumReceiveMessageSize = MeetingHub.MaxMessageBytes);
        return services.AddSingleton<MeetingSettings>().AddSingleton<IMeetingRoomService, MeetingRoomService>();
    }

    public static WebApplication MapLive(this WebApplication app)
    {
        app.MapHub<LiveHub>(LiveHub.Path);
        app.MapHub<MeetingHub>(MeetingHub.Path);
        return app;
    }
}
