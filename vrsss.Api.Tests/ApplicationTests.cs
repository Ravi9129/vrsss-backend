using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Constants;
using vrsss.Api.Enums;
using vrsss.Api.Tests.Support;

namespace vrsss.Api.Tests;

public class ApplicationTests(ApiFactory api) : ApiTest(api)
{
    [Fact]
    public async Task The_same_email_applies_once_but_again_after_taking_it_back()
    {
        var (candidate, email) = await CandidateAsync();
        var (admin, _) = await TeamAsync();
        var job = await JobAsync();
        var applicationId = await ApplyAsync(candidate, job, email);
        await RefusedAsync(HttpStatusCode.Conflict, await SendApplicationAsync(Api.CreateClient(), job, email.ToUpperInvariant()));

        await OkAsync(await candidate.PostAsync($"/api/candidates/me/applications/{applicationId}/withdraw", null));

        await RefusedAsync(HttpStatusCode.Conflict,
            await admin.PutAsJsonAsync($"/api/applications/{applicationId}/status", new { statusName = "Shortlisted" }), "took this application back");
        Assert.NotEqual(applicationId, await ApplyAsync(candidate, job, email));
    }

    [Fact]
    public async Task Nobody_can_take_back_the_application_of_someone_else()
    {
        var (owner, email) = await CandidateAsync();
        var (stranger, _) = await CandidateAsync();
        var applicationId = await ApplyAsync(owner, await JobAsync(), email);
        await RefusedAsync(HttpStatusCode.NotFound, await stranger.PostAsync($"/api/candidates/me/applications/{applicationId}/withdraw", null));
    }

    [Fact]
    public async Task One_click_needs_a_full_profile_and_copies_it()
    {
        var (candidate, _) = await CandidateAsync();
        var job = await JobAsync();
        await RefusedAsync(HttpStatusCode.BadRequest, await QuickApplyAsync(), "to your profile first");

        await OkAsync(await candidate.PutAsJsonAsync("/api/candidates/me", new
        {
            fullName = "Quick Test", mobileNumber = "9000000001", primarySkills = "Java", highestEducation = "MCA",
            cityId = await CityIdAsync(), experienceYears = 3.5, noticePeriodDays = 30, expectedCtc = "12 LPA"
        }));
        var file = new ByteArrayContent(Encoding.ASCII.GetBytes("%PDF-1.4 saved"));
        await OkAsync(await candidate.PutAsync("/api/candidates/me/resume", new MultipartFormDataContent { { file, "resume", "mine.pdf" } }));
        await OkAsync(await QuickApplyAsync());

        var saved = await Api.QueryAsync(db => db.JobApplications.Include(item => item.Resume).SingleAsync(item => item.JobId == job.JobId));
        Assert.Equal((3.5m, 30, "12 LPA", "mine.pdf"), (saved.ExperienceYears, saved.NoticePeriodDays, saved.ExpectedCtc, saved.ResumeName));
        Assert.Equal("%PDF-1.4 saved", Encoding.ASCII.GetString(saved.Resume!.Content));

        Task<HttpResponseMessage> QuickApplyAsync() => candidate.PostAsJsonAsync("/api/candidates/me/applications", new { jobId = job.JobId });
    }

    [Fact]
    public async Task The_list_is_cut_into_pages_and_a_percent_sign_is_not_a_wildcard()
    {
        var (admin, _) = await TeamAsync();
        var job = await JobAsync();
        for (var i = 0; i < 3; i++)
        {
            await ApplyAsync(Api.CreateClient(), job, NewEmail());
        }
        var second = await GetAsync(admin, $"/api/applications?jobId={job.JobId}&pageSize=2&page=2");
        Assert.Equal(3, second.GetProperty("total").GetInt32());
        Assert.Equal(1, second.GetProperty("items").GetArrayLength());
        Assert.Equal(0, (await GetAsync(admin, $"/api/applications?jobId={job.JobId}&search=%25")).GetProperty("total").GetInt32());
        await RefusedAsync(HttpStatusCode.BadRequest, await admin.GetAsync("/api/applications?pageSize=1000"));
    }

    [Fact]
    public async Task A_member_needs_access_and_a_candidate_never_has_it()
    {
        var (member, _) = await TeamAsync(UserRole.Member, Access(AdminPages.Jobs));
        var (candidate, _) = await CandidateAsync();
        await RefusedAsync(HttpStatusCode.Forbidden, await member.GetAsync("/api/applications"));
        await RefusedAsync(HttpStatusCode.Forbidden, await member.GetAsync("/api/offers"));
        await RefusedAsync(HttpStatusCode.Forbidden, await member.GetAsync("/api/activity-logs"));
        await GetAsync(member, "/api/jobs/team");
        Assert.Equal(HttpStatusCode.Forbidden, (await candidate.GetAsync("/api/dashboard")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await member.GetAsync("/api/candidates/me/applications")).StatusCode);
    }

    [Fact]
    public async Task My_work_shows_the_candidates_of_my_jobs_until_they_are_hired()
    {
        var (recruiter, user) = await TeamAsync();
        var job = await JobAsync(item => item.RecruiterId = user.UserId);
        var applicationId = await ApplyAsync(Api.CreateClient(), job, NewEmail());
        Assert.Equal(1, (await GetAsync(recruiter, "/api/my-work")).GetProperty("applications").GetArrayLength());

        await OkAsync(await recruiter.PutAsJsonAsync($"/api/applications/{applicationId}/status", new { statusName = "Hired" }));

        var work = await GetAsync(recruiter, "/api/my-work");
        Assert.Equal(0, work.GetProperty("applications").GetArrayLength());
        Assert.Equal(1, work.GetProperty("jobs")[0].GetProperty("hired").GetInt32());
    }
}
