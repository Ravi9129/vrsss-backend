using System.Net;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;
using vrsss.Api.DTOs.Meetings;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Tests.Support;

namespace vrsss.Api.Tests;

public class MeetingTests(ApiFactory api) : ApiTest(api)
{
    [Fact]
    public async Task Two_people_meet_exchange_their_connection_details_and_leave()
    {
        var interview = await InterviewAsync(DateTimeOffset.UtcNow.AddMinutes(5));
        var (admin, user) = await TeamAsync();
        await using var team = await ConnectAsync(admin.DefaultRequestHeaders.Authorization!.Parameter);
        await using var guest = await ConnectAsync(null);
        var joined = new TaskCompletionSource<MeetingParticipantDto>();
        var signal = new TaskCompletionSource<(string From, string Payload)>();
        team.On<MeetingParticipantDto>("participantJoined", person => joined.SetResult(person));
        team.On<string, string>("signal", (from, payload) => signal.SetResult((from, payload)));

        // A signed-in member cannot join under another name.
        Assert.Empty(await team.InvokeAsync<List<MeetingParticipantDto>>("Join", interview.MeetingCode, "Somebody else"));
        var others = await guest.InvokeAsync<List<MeetingParticipantDto>>("Join", interview.MeetingCode, "Asha");
        Assert.Equal((user.FullName, true), (Assert.Single(others).Name, others[0].IsTeam));
        var person = await joined.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(("Asha", false), (person.Name, person.IsTeam));

        await guest.InvokeAsync("Signal", others[0].ConnectionId, "offer");
        Assert.Equal((person.ConnectionId, "offer"), await signal.Task.WaitAsync(TimeSpan.FromSeconds(5)));

        await guest.InvokeAsync("Leave");
        var attendance = await Api.QueryAsync(db => db.InterviewAttendances
            .Where(item => item.InterviewId == interview.InterviewId).OrderBy(item => item.JoinedAt).ToListAsync());
        Assert.Equal(2, attendance.Count);
        Assert.NotNull(attendance[1].LeftAt);
    }

    [Fact]
    public async Task Signals_never_reach_another_room()
    {
        await using var one = await ConnectAsync(null);
        await using var two = await ConnectAsync(null);
        await using var witness = await ConnectAsync(null);
        var first = await InterviewAsync(DateTimeOffset.UtcNow);
        var second = await InterviewAsync(DateTimeOffset.UtcNow);
        await one.InvokeAsync<List<MeetingParticipantDto>>("Join", first.MeetingCode, "One");
        await two.InvokeAsync<List<MeetingParticipantDto>>("Join", second.MeetingCode, "Two");
        var inSecond = await witness.InvokeAsync<List<MeetingParticipantDto>>("Join", second.MeetingCode, "Witness");
        var received = new List<string>();
        var done = new TaskCompletionSource();
        two.On<string, string>("signal", (_, payload) =>
        {
            received.Add(payload);
            if (payload == "right room")
            {
                done.SetResult();
            }
        });

        await one.InvokeAsync("Signal", inSecond[0].ConnectionId, "wrong room");
        await witness.InvokeAsync("Signal", inSecond[0].ConnectionId, "right room");
        await done.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(["right room"], received);
    }

    [Theory]
    [InlineData(60, InterviewStatus.Scheduled, "opens 15 minutes before")]
    [InlineData(-120, InterviewStatus.Scheduled, "is over")]
    [InlineData(0, InterviewStatus.Cancelled, "was cancelled")]
    public async Task The_room_is_open_only_around_the_interview(int minutesFromNow, InterviewStatus status, string message)
    {
        var interview = await InterviewAsync(DateTimeOffset.UtcNow.AddMinutes(minutesFromNow), status);
        await using var guest = await ConnectAsync(null);
        var error = await Assert.ThrowsAsync<HubException>(() =>
            guest.InvokeAsync<List<MeetingParticipantDto>>("Join", interview.MeetingCode, "Asha"));
        Assert.Contains(message, error.Message);
    }

    [Fact]
    public async Task A_wrong_link_opens_nothing_and_live_updates_need_a_sign_in()
    {
        await RefusedAsync(HttpStatusCode.NotFound, await Api.CreateClient().GetAsync("/api/meetings/wrong"));
        await Assert.ThrowsAnyAsync<Exception>(() => ConnectAsync(null, "/hubs/live"));
    }

    private async Task<Interview> InterviewAsync(DateTimeOffset at, InterviewStatus status = InterviewStatus.Scheduled)
    {
        var interview = new Interview
        {
            JobApplicationId = await ApplyAsync(Api.CreateClient(), await JobAsync(), NewEmail()), Round = "Round 1",
            Interviewer = NewName("Interviewer"), Mode = "Video call", ScheduledAt = at, DurationMinutes = 30, Status = status,
            MeetingCode = Guid.NewGuid().ToString("N")
        };
        await Api.WithDbAsync(db =>
        {
            db.Interviews.Add(interview);
            return db.SaveChangesAsync();
        });
        return interview;
    }

    private async Task<HubConnection> ConnectAsync(string? token, string path = "/hubs/meeting")
    {
        var connection = new HubConnectionBuilder()
            .WithUrl($"http://localhost{path}", options =>
            {
                options.HttpMessageHandlerFactory = _ => Api.Server.CreateHandler();
                options.Transports = HttpTransportType.LongPolling;
                options.AccessTokenProvider = () => Task.FromResult(token);
                // The way a browser sends it on a live connection.
                if (token is not null)
                {
                    options.Url = new Uri($"http://localhost{path}?access_token={token}");
                }
            })
            .Build();
        await connection.StartAsync();
        return connection;
    }
}
