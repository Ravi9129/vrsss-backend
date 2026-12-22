using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Tests.Support;

namespace vrsss.Api.Tests;

/// <summary>Double clicks, records that are over, and values that no form sends.</summary>
public class EdgeCaseTests(ApiFactory api) : ApiTest(api)
{
    [Fact]
    public async Task An_application_that_was_taken_back_gets_no_offer_or_interview_again()
    {
        var (admin, _) = await TeamAsync();
        var (candidate, email) = await CandidateAsync();
        var applicationId = await ApplyAsync(candidate, await JobAsync(), email);
        await OkAsync(await admin.PostAsJsonAsync("/api/offers", Offer(applicationId)));
        await OkAsync(await admin.PostAsJsonAsync("/api/interviews", Interview(applicationId, NewName("Interviewer"), 30)));
        await OkAsync(await candidate.PostAsync($"/api/candidates/me/applications/{applicationId}/withdraw", null));

        var offerId = await Api.QueryAsync(db => db.Offers.Where(item => item.JobApplicationId == applicationId).Select(item => item.OfferId).SingleAsync());
        var interviewId = await Api.QueryAsync(db => db.Interviews.Where(item => item.JobApplicationId == applicationId).Select(item => item.InterviewId).SingleAsync());
        await RefusedAsync(HttpStatusCode.Conflict, await admin.PutAsJsonAsync($"/api/offers/{offerId}", Offer(applicationId)), "took this application back");
        await RefusedAsync(HttpStatusCode.Conflict,
            await admin.PutAsJsonAsync($"/api/interviews/{interviewId}", Interview(applicationId, "Someone", 30)), "took this application back");
    }

    [Fact]
    public async Task A_signed_in_candidate_cannot_apply_twice_with_another_email()
    {
        var (candidate, email) = await CandidateAsync();
        var job = await JobAsync();
        await ApplyAsync(candidate, job, email);
        await RefusedAsync(HttpStatusCode.Conflict, await SendApplicationAsync(candidate, job, NewEmail()), "already applied");
    }

    [Fact]
    public async Task Five_applications_at_the_same_moment_make_one()
    {
        var job = await JobAsync();
        var email = NewEmail();
        var client = Api.CreateClient();
        await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => SendApplicationAsync(client, job, email)));
        Assert.Equal(1, await Api.QueryAsync(db => db.JobApplications.CountAsync(item => item.JobId == job.JobId)));
    }

    [Fact]
    public async Task Five_interviews_at_the_same_moment_book_an_interviewer_once()
    {
        var (admin, _) = await TeamAsync();
        var job = await JobAsync();
        var interviewer = NewName("Interviewer");
        var ids = new List<int>();
        for (var i = 0; i < 5; i++)
        {
            ids.Add(await ApplyAsync(Api.CreateClient(), job, NewEmail()));
        }
        await Task.WhenAll(ids.Select(id => admin.PostAsJsonAsync("/api/interviews", Interview(id, interviewer, 30))));
        Assert.Equal(1, await Api.QueryAsync(db => db.Interviews.CountAsync(item => item.Interviewer == interviewer)));
    }

    [Theory]
    [InlineData("/api/applications?page=2147483647&pageSize=100")]
    [InlineData("/api/applications?search=%00")]
    [InlineData("/api/jobs?page=2147483647&pageSize=100")]
    [InlineData("/api/jobs?search=%00")]
    [InlineData("/api/jobs/2147483647")]
    [InlineData("/api/interviews/calendar?from=9999-12-01&to=9999-12-31")]
    [InlineData("/api/interviews/calendar?from=0001-01-01&to=0001-01-31")]
    [InlineData("/api/reports?from=0001-01-01&to=9999-12-31")]
    [InlineData("/api/activity-logs?page=-1")]
    public async Task Strange_addresses_are_never_a_server_error(string path)
    {
        var (admin, _) = await TeamAsync();
        var response = await admin.GetAsync(path);
        Assert.True((int)response.StatusCode < 500, $"{path}: {(int)response.StatusCode}");
    }

    [Fact]
    public async Task Strange_values_are_never_a_server_error()
    {
        var (admin, _) = await TeamAsync();
        var applicationId = await ApplyAsync(Api.CreateClient(), await JobAsync(), NewEmail());
        var anyone = Api.CreateClient();
        HttpResponseMessage[] answers =
        [
            await admin.PostAsJsonAsync("/api/interviews", new
            {
                jobApplicationId = applicationId, round = "HR", scheduledAt = DateTimeOffset.MaxValue, durationMinutes = 30, mode = "Phone call",
                interviewer = "Far away", status = "Scheduled"
            }),
            await admin.PostAsJsonAsync($"/api/applications/{applicationId}/notes", new { text = "a\0b" }),
            await anyone.PostAsJsonAsync("/api/auth/login", new { email = "a\0@example.com", password = "x\0" }),
            await anyone.PostAsJsonAsync("/api/auth/reset-password", new { token = "\0", newPassword = ApiFactory.Password }),
            await anyone.PostAsJsonAsync("/api/enquiries", new
            {
                fullName = "A\0B", email = "a@example.com", phone = "9000000001", company = "C", serviceName = "S", enquiryMsg = "Hello\0there, this is long enough."
            })
        ];
        Assert.All(answers, answer => Assert.True((int)answer.StatusCode < 500, $"{answer.RequestMessage!.RequestUri}: {(int)answer.StatusCode}"));
    }

    [Fact]
    public async Task A_city_of_a_client_or_a_profile_says_why_it_stays()
    {
        var (admin, _) = await TeamAsync();
        var city = new City { Name = NewName("City") };
        await Api.WithDbAsync(db =>
        {
            db.Clients.Add(new Client { Name = NewName("Client"), City = city });
            return db.SaveChangesAsync();
        });
        await RefusedAsync(HttpStatusCode.Conflict, await admin.DeleteAsync($"/api/cities/{city.CityId}"), "uses this location");
    }

    private static object Offer(int applicationId) => new { jobApplicationId = applicationId, ctc = "12 LPA", joiningDate = "2027-02-01", status = "Sent" };

    private static object Interview(int applicationId, string interviewer, int minutes) => new
    {
        jobApplicationId = applicationId, round = "HR", scheduledAt = DateTimeOffset.UtcNow.Date.AddDays(2).AddHours(5).ToString("yyyy-MM-ddTHH:mm:ssZ"),
        durationMinutes = minutes, mode = "Phone call", interviewer, status = "Scheduled"
    };
}
