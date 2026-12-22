using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using vrsss.Api.Data;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Tests.Support;

/// <summary>Runs the real API on its own database, vrsss_test, which starts empty on every run. The vrsss database is never touched.</summary>
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string Password = "Test-password-1";
    private const string Connection = "Host=127.0.0.1;Port=5432;Database=vrsss_test;Username=postgres";

    public FakeEmailSender EmailSender { get; } = new();

    public async Task InitializeAsync()
    {
        await WithDbAsync(async db =>
        {
            if (db.Database.GetDbConnection().Database != "vrsss_test")
            {
                throw new InvalidOperationException("The tests delete their database first, so they only run on vrsss_test.");
            }
            db.Database.EnsureDeleted();
            // Not MigrateAsync: the first admin is added by the seeding of Update-Database, which is not async.
            db.Database.Migrate();
            db.Cities.Add(new City { Name = "Pune" });
            db.JobMasters.AddRange(
                Status("Pending", ApplicationOutcome.InProgress), Status("Shortlisted", ApplicationOutcome.InProgress),
                Status("Hired", ApplicationOutcome.Hired), Status("Rejected", ApplicationOutcome.Rejected));
            await db.SaveChangesAsync();
        });
    }

    async Task IAsyncLifetime.DisposeAsync() => await base.DisposeAsync();

    public async Task WithDbAsync(Func<AppDbContext, Task> work)
    {
        await using var scope = Services.CreateAsyncScope();
        await work(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    public async Task<T> QueryAsync<T>(Func<AppDbContext, Task<T>> query)
    {
        await using var scope = Services.CreateAsyncScope();
        return await query(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    /// <summary>Sends the waiting emails now instead of waiting for the worker.</summary>
    public async Task SendEmailsAsync()
    {
        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<IEmailQueueService>().SendDueAsync(CancellationToken.None);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Default", Connection);
        builder.UseSetting("RateLimit:PublicPostsPerMinute", "10000");
        builder.UseSetting("Backup:Enabled", "false");
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IEmailSender>(EmailSender);
            // The tests send emails themselves, so that they know when.
            foreach (var worker in services.Where(item => item.ImplementationType?.Namespace == "vrsss.Api.Workers").ToList())
            {
                services.Remove(worker);
            }
        });
    }

    private static JobMaster Status(string name, ApplicationOutcome outcome) =>
        new() { Kind = JobMasterKind.ApplicationStatus, Name = name, Outcome = outcome };
}
