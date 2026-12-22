using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using vrsss.Api.Enums;
using vrsss.Api.Tests.Support;

namespace vrsss.Api.Tests;

public class ActivityAndReportTests(ApiFactory api) : ApiTest(api)
{
    [Fact]
    public async Task The_log_names_the_member_and_never_shows_a_password()
    {
        const string secret = "Secret-password-9";
        var (admin, user) = await TeamAsync();
        var job = await JobAsync();
        await OkAsync(await admin.PutAsJsonAsync($"/api/jobs/{job.JobId}/status", new { status = "Closed" }));
        await OkAsync(await admin.DeleteAsync($"/api/jobs/{job.JobId}"));
        var (_, member) = await TeamAsync(UserRole.Member);
        await OkAsync(await admin.PutAsJsonAsync($"/api/users/{member.UserId}", new
        {
            fullName = member.FullName, email = member.Email, password = secret, role = "Member", isActive = true,
            pageAccess = new[] { new { page = "jobs", read = true } }
        }));

        var logs = await Api.QueryAsync(db => db.ActivityLogs.Where(log => log.UserId == user.UserId).OrderBy(log => log.ActivityLogId).ToListAsync());
        Assert.Equal([ActivityAction.Changed, ActivityAction.Deleted, ActivityAction.Changed], logs.Select(log => log.Action));
        Assert.Equal("Status: Open → Closed", logs[0].Details);
        Assert.Equal("Password changed; Page access saved", logs[2].Details);
        Assert.DoesNotContain(logs, log => log.Details.Contains(secret) || log.Details.Contains(ApiFactory.Password));
    }

    [Fact]
    public async Task What_visitors_do_is_not_in_the_team_log()
    {
        var before = await Api.QueryAsync(db => db.ActivityLogs.CountAsync());
        await ApplyAsync(Api.CreateClient(), await JobAsync(), NewEmail());
        Assert.Equal(before, await Api.QueryAsync(db => db.ActivityLogs.CountAsync()));
    }

    [Fact]
    public async Task The_report_counts_hires_and_the_days_they_took()
    {
        var (admin, _) = await TeamAsync();
        var job = await JobAsync();
        var hired = await ApplyAsync(Api.CreateClient(), job, NewEmail());
        await ApplyAsync(Api.CreateClient(), job, NewEmail());
        await Api.WithDbAsync(db => db.JobApplications.Where(item => item.JobApplicationId == hired)
            .ExecuteUpdateAsync(update => update.SetProperty(item => item.CreatedAt, DateTimeOffset.UtcNow.AddDays(-10))));
        await OkAsync(await admin.PutAsJsonAsync($"/api/applications/{hired}/status", new { statusName = "Hired" }));

        var report = await GetAsync(admin, "/api/reports");
        var row = report.GetProperty("jobs").EnumerateArray().Single(item => item.GetProperty("jobTitle").GetString() == job.Title);
        Assert.Equal(2, row.GetProperty("applications").GetInt32());
        Assert.Equal(1, row.GetProperty("hired").GetInt32());
        Assert.Equal(10, row.GetProperty("averageDaysToHire").GetDouble());
        Assert.Equal(1, row.GetProperty("statusCounts").GetProperty("Pending").GetInt32());
    }
}
