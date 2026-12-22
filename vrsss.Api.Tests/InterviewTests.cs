using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Tests.Support;

namespace vrsss.Api.Tests;

public class InterviewTests(ApiFactory api) : ApiTest(api)
{
    private static readonly DateTimeOffset Tomorrow = DateTimeOffset.UtcNow.AddDays(1);

    [Fact]
    public async Task An_interviewer_has_one_interview_at_a_time()
    {
        var (admin, _) = await TeamAsync();
        var interviewer = NewName("Interviewer");
        var first = await ApplyAsync(Api.CreateClient(), await JobAsync(), NewEmail());
        var second = await ApplyAsync(Api.CreateClient(), await JobAsync(), NewEmail());
        await OkAsync(await ScheduleAsync(admin, first, interviewer, Tomorrow));

        await RefusedAsync(HttpStatusCode.Conflict,
            await ScheduleAsync(admin, second, interviewer.ToUpperInvariant(), Tomorrow.AddMinutes(29)), "already has an interview");
        // Directly after the first one is fine, and so is another interviewer.
        await OkAsync(await ScheduleAsync(admin, second, interviewer, Tomorrow.AddMinutes(30)));
        await RefusedAsync(HttpStatusCode.Conflict,
            await ScheduleAsync(admin, first, NewName("Interviewer"), Tomorrow.AddMinutes(10)), "already has an interview");
    }

    [Fact]
    public async Task Saving_an_interview_again_does_not_clash_with_itself_and_a_new_time_asks_the_candidate_again()
    {
        var (admin, _) = await TeamAsync();
        var (candidate, email) = await CandidateAsync();
        var applicationId = await ApplyAsync(candidate, await JobAsync(), email);
        var interviewer = NewName("Interviewer");
        await OkAsync(await ScheduleAsync(admin, applicationId, interviewer, Tomorrow));
        var interview = await FindAsync(applicationId);
        await OkAsync(await candidate.PutAsJsonAsync($"/api/candidates/me/interviews/{interview.InterviewId}/response", new { response = "Confirmed" }));

        await OkAsync(await admin.PutAsJsonAsync($"/api/interviews/{interview.InterviewId}", Body(applicationId, interviewer, interview.ScheduledAt)));
        Assert.Equal(InterviewResponse.Confirmed, (await FindAsync(applicationId)).CandidateResponse);

        await OkAsync(await admin.PutAsJsonAsync($"/api/interviews/{interview.InterviewId}", Body(applicationId, interviewer, Tomorrow.AddMinutes(15))));
        var moved = await FindAsync(applicationId);
        Assert.Equal(InterviewResponse.Waiting, moved.CandidateResponse);
        Assert.Equal(interview.MeetingCode, moved.MeetingCode);

        await Api.SendEmailsAsync();
        var subjects = Api.EmailSender.Sent.Where(sent => sent.ToEmail == email).Select(sent => sent.Subject).ToList();
        Assert.Single(subjects, subject => subject.StartsWith("Interview scheduled"));
        Assert.Single(subjects, subject => subject.StartsWith("Interview changed"));
    }

    [Fact]
    public async Task Only_the_candidate_answers_and_a_new_time_must_be_in_the_future()
    {
        var (admin, _) = await TeamAsync();
        var (candidate, email) = await CandidateAsync();
        var (stranger, _) = await CandidateAsync();
        var applicationId = await ApplyAsync(candidate, await JobAsync(), email);
        await OkAsync(await ScheduleAsync(admin, applicationId, NewName("Interviewer"), Tomorrow));
        var path = $"/api/candidates/me/interviews/{(await FindAsync(applicationId)).InterviewId}/response";

        await RefusedAsync(HttpStatusCode.NotFound, await stranger.PutAsJsonAsync(path, new { response = "Confirmed" }));
        await RefusedAsync(HttpStatusCode.BadRequest,
            await candidate.PutAsJsonAsync(path, new { response = "RescheduleRequested", requestedTime = DateTimeOffset.UtcNow.AddDays(-1) }));
        await OkAsync(await candidate.PutAsJsonAsync(path, new { response = "RescheduleRequested", requestedTime = Tomorrow.AddDays(1) }));
        Assert.Equal(InterviewResponse.RescheduleRequested, (await FindAsync(applicationId)).CandidateResponse);
    }

    [Fact]
    public async Task Scorecards_give_the_application_an_average_rating()
    {
        var (admin, _) = await TeamAsync();
        var job = await JobAsync();
        var better = await ApplyAsync(Api.CreateClient(), job, NewEmail());
        await ApplyAsync(Api.CreateClient(), job, NewEmail());
        await OkAsync(await ScheduleAsync(admin, better, NewName("Interviewer"), Tomorrow));
        var path = $"/api/interviews/{(await FindAsync(better)).InterviewId}/scorecards";
        // Saving twice changes the one scorecard of this reviewer.
        foreach (var rating in new[] { 1, 4 })
        {
            await OkAsync(await admin.PutAsJsonAsync($"{path}/mine",
                new { technicalRating = rating, communicationRating = 5, problemSolvingRating = 3, recommendation = "Yes" }));
        }
        Assert.Equal(1, (await GetAsync(admin, path)).GetArrayLength());
        var best = (await GetAsync(admin, $"/api/applications?jobId={job.JobId}&sort=Rating")).GetProperty("items")[0];
        Assert.Equal(better, best.GetProperty("jobApplicationId").GetInt32());
        Assert.Equal(4, best.GetProperty("averageRating").GetDouble());
    }

    private static Task<HttpResponseMessage> ScheduleAsync(HttpClient admin, int applicationId, string interviewer, DateTimeOffset at) =>
        admin.PostAsJsonAsync("/api/interviews", Body(applicationId, interviewer, at));

    private static object Body(int applicationId, string interviewer, DateTimeOffset at) => new
    {
        jobApplicationId = applicationId, round = "Round 1", scheduledAt = at, durationMinutes = 30,
        mode = "Video call", interviewer, useVideoRoom = true, status = "Scheduled"
    };

    private Task<Interview> FindAsync(int applicationId) =>
        Api.QueryAsync(db => db.Interviews.AsNoTracking().FirstAsync(item => item.JobApplicationId == applicationId));
}
