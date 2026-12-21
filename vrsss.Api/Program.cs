using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Data.Seeding;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Seeding;
using vrsss.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// PostgreSQL. UseNpgsql is the name of the PostgreSQL provider for Entity Framework.
var connectionString = configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>((services, options) => options
    .UseNpgsql(connectionString)
    // Runs at the end of Update-Database, not when the API starts.
    .UseSeeding((db, _) => services.GetRequiredService<IDataSeeder>().Seed((AppDbContext)db)));
builder.Services.AddSingleton<IDataSeeder, AdminSeeder>();

// The classes a request passes through.
builder.Services.AddRepositories();
builder.Services.AddFactories();
builder.Services.AddServices();

// Sign-in, access and limits.
builder.Services.AddSecurity();
builder.Services.AddTokenAuthentication();
builder.Services.AddWebsiteCors(configuration);
builder.Services.AddPublicPostLimit(configuration);

// Controllers, errors and API description.
builder.Services.AddApiControllers();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler(_ => { });

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}
else
{
    // Not in development: a redirect would break the website's calls to http://localhost:5047.
    app.UseHttpsRedirection();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();

app.Run();
