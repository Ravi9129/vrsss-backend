using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Models;
using vrsss.Api.Enums;
using vrsss.Api.Tests.Support;

namespace vrsss.Api.Tests;

public class JobTests(ApiFactory api) : ApiTest(api)
{
    [Fact]
    public async Task Visitors_see_only_jobs_they_can_apply_for()
    {
        var department = NewName("Department");
        var open = await JobAsync(job => job.Department = department);
        await JobAsync(job => { job.Department = department; job.LastDate = IndiaTime.Today(); });
        await JobAsync(job => { job.Department = department; job.Status = JobStatus.OnHold; });
        var closed = await JobAsync(job => { job.Department = department; job.Status = JobStatus.Closed; });
        var expired = await JobAsync(job => { job.Department = department; job.LastDate = IndiaTime.Today().AddDays(-1); });

        var visitor = Api.CreateClient();
        var page = await GetAsync(visitor, $"/api/jobs?department={Uri.EscapeDataString(department)}&pageSize=1");
        Assert.Equal(2, page.GetProperty("total").GetInt32());
        Assert.Equal(1, page.GetProperty("items").GetArrayLength());
        Assert.False(page.GetProperty("items")[0].TryGetProperty("clientName", out _));

        await GetAsync(visitor, $"/api/jobs/{open.JobId}");
        await RefusedAsync(HttpStatusCode.NotFound, await visitor.GetAsync($"/api/jobs/{closed.JobId}"));
        await RefusedAsync(HttpStatusCode.BadRequest, await SendApplicationAsync(visitor, expired, NewEmail()), "no longer open");
    }

    [Fact]
    public async Task An_expired_job_needs_a_new_last_date_before_it_opens_again()
    {
        var (admin, _) = await TeamAsync();
        var job = await JobAsync(item => { item.Status = JobStatus.Closed; item.LastDate = IndiaTime.Today().AddDays(-1); });
        await RefusedAsync(HttpStatusCode.BadRequest, await admin.PutAsJsonAsync($"/api/jobs/{job.JobId}/status", new { status = "Open" }), "last date");
    }

    [Fact]
    public async Task Job_alerts_go_once_to_candidates_with_a_matching_skill()
    {
        var (admin, _) = await TeamAsync();
        var (matching, matchingEmail) = await CandidateAsync();
        var (other, otherEmail) = await CandidateAsync();
        await SaveSkillsAsync(matching, "Kotlin, SQL");
        await SaveSkillsAsync(other, "Payroll");

        var title = NewName("Kotlin Developer");
        await OkAsync(await admin.PostAsJsonAsync("/api/jobs", new
        {
            jobTitle = title, cityId = await CityIdAsync(), openings = 1, department = "Engineering",
            employmentType = "Full-time", jobDescription = "Work", requirements = "Skills", skills = "kotlin", status = "OnHold"
        }));
        var jobId = await Api.QueryAsync(db => db.Jobs.Where(job => job.Title == title).Select(job => job.JobId).SingleAsync());
        foreach (var status in new[] { "Open", "Closed", "Open" })
        {
            await OkAsync(await admin.PutAsJsonAsync($"/api/jobs/{jobId}/status", new { status }));
        }

        await Api.SendEmailsAsync();
        Assert.Single(Api.EmailSender.Sent, sent => sent.ToEmail == matchingEmail && sent.Subject.Contains(title));
        Assert.DoesNotContain(Api.EmailSender.Sent, sent => sent.ToEmail == otherEmail && sent.Subject.Contains(title));
    }

    private static async Task SaveSkillsAsync(HttpClient candidate, string primarySkills) =>
        await OkAsync(await candidate.PutAsJsonAsync("/api/candidates/me",
            new { fullName = "Alert Test", mobileNumber = "9000000001", primarySkills, wantsJobAlerts = true }));
}
