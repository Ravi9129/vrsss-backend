using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using vrsss.Api.Entities;
using vrsss.Api.Enums;

namespace vrsss.Api.Tests.Support;

/// <summary>What every test class needs: people, jobs and applications, made with a new name each time.</summary>
[Collection(ApiCollection.Name)]
public abstract class ApiTest
{
    private static int _number;

    protected ApiTest(ApiFactory api)
    {
        Api = api;
    }

    protected ApiFactory Api { get; }

    protected static string NewName(string start) => $"{start} {Interlocked.Increment(ref _number)}";

    protected static string NewEmail() => $"person{Interlocked.Increment(ref _number)}@example.com";

    /// <summary>A signed-in admin, or a member with the given access.</summary>
    protected async Task<(HttpClient Client, User User)> TeamAsync(UserRole role = UserRole.Admin, params PageAccess[] access)
    {
        var user = new User { FullName = NewName("Member"), Email = NewEmail(), Role = role, PageAccess = [.. access] };
        user.SetPassword(ApiFactory.Password, mustChange: false);
        await Api.WithDbAsync(db =>
        {
            db.Users.Add(user);
            return db.SaveChangesAsync();
        });
        return (await SignInAsync(user.Email), user);
    }

    protected async Task<(HttpClient Client, string Email)> CandidateAsync()
    {
        var email = NewEmail();
        var client = Api.CreateClient();
        var result = await OkAsync(await client.PostAsJsonAsync("/api/candidates/register", new
        {
            fullName = NewName("Candidate"), email, mobileNumber = "9000000001", password = ApiFactory.Password
        }));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.GetProperty("token").GetString());
        return (client, email);
    }

    protected async Task<HttpClient> SignInAsync(string email, string password = ApiFactory.Password)
    {
        var client = Api.CreateClient();
        var result = await OkAsync(await client.PostAsJsonAsync("/api/auth/login", new { email, password }));
        var account = result.GetProperty("team").ValueKind == JsonValueKind.Object ? result.GetProperty("team") : result.GetProperty("candidate");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", account.GetProperty("token").GetString());
        return client;
    }

    protected async Task<Job> JobAsync(Action<Job>? change = null)
    {
        var job = new Job { Title = NewName("Job"), CityId = await CityIdAsync(), Department = "Engineering", Skills = "Java, SQL", Openings = 2 };
        change?.Invoke(job);
        await Api.WithDbAsync(db =>
        {
            db.Jobs.Add(job);
            return db.SaveChangesAsync();
        });
        return job;
    }

    /// <summary>Applies with the form of the website and returns the id of the application.</summary>
    protected async Task<int> ApplyAsync(HttpClient client, Job job, string email)
    {
        await OkAsync(await SendApplicationAsync(client, job, email));
        return await Api.QueryAsync(db => db.JobApplications.Where(item => item.JobId == job.JobId && item.Email == email)
            .OrderByDescending(item => item.JobApplicationId).Select(item => item.JobApplicationId).FirstAsync());
    }

    protected async Task<HttpResponseMessage> SendApplicationAsync(HttpClient client, Job job, string email)
    {
        var resume = new ByteArrayContent(Encoding.ASCII.GetBytes("%PDF-1.4 test"));
        return await client.PostAsync("/api/applications", new MultipartFormDataContent
        {
            { new StringContent(Job.ToCode(job.JobId)), "jobCode" }, { new StringContent(job.Title), "jobTitle" },
            { new StringContent(NewName("Applicant")), "fullName" }, { new StringContent(email), "email" },
            { new StringContent("9000000001"), "mobileNumber" }, { new StringContent("Java"), "primarySkills" },
            { new StringContent("B.Tech"), "highestEducation" }, { new StringContent($"{await CityIdAsync()}"), "cityId" },
            { resume, "resume", "resume.pdf" }
        });
    }

    protected Task<int> CityIdAsync() => Api.QueryAsync(db => db.Cities.Select(city => city.CityId).FirstAsync());

    protected static async Task<JsonElement> OkAsync(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, $"{(int)response.StatusCode}: {text}");
        return JsonDocument.Parse(text).RootElement.GetProperty("dataObj");
    }

    protected static async Task<JsonElement> GetAsync(HttpClient client, string path) => await OkAsync(await client.GetAsync(path));

    protected static async Task RefusedAsync(HttpStatusCode status, HttpResponseMessage response, string message = "")
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(status == response.StatusCode, $"Expected {status}, got {response.StatusCode}: {text}");
        Assert.Contains(message, text);
    }

    protected static PageAccess Access(string page, bool write = false) => new() { Page = page, Read = true, Write = write };
}
