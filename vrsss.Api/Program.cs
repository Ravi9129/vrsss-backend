using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using vrsss.Api.Data;
using vrsss.Api.Data.Interceptors;
using vrsss.Api.Data.Seeding;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Seeding;
using vrsss.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// Database: PostgreSQL now, MSSQL Server later.
// To move to MSSQL: 1. comment UseNpgsql and uncomment UseSqlServer here, 2. do the same with the connection string in
// appsettings, 3. uncomment the SqlServer package in vrsss.Api.csproj, 4. make new migrations, because the present ones are for PostgreSQL.
var connectionString = configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>((services, options) => options
    .UseNpgsql(connectionString)
    // .UseSqlServer(connectionString)
    .AddInterceptors(services.GetRequiredService<ActivityLogInterceptor>())
    // Runs at the end of Update-Database, not when the API starts.
    .UseSeeding((db, _) => services.GetRequiredService<IDataSeeder>().Seed((AppDbContext)db)));
builder.Services.AddScoped<ActivityLogInterceptor>();
builder.Services.AddSingleton<IDataSeeder, AdminSeeder>();

// The classes a request passes through.
builder.Services.AddRepositories();
builder.Services.AddFactories();
builder.Services.AddServices();

// Emails, the daily backup, live updates and the video room.
builder.Services.AddWorkers();
builder.Services.AddLive();

// Sign-in, access and limits.
builder.Services.AddSecurity();
builder.Services.AddTokenAuthentication();
builder.Services.AddPublicPostLimit(configuration);

// CORS: the websites that may call this API, from "Cors:Origins" in appsettings (https://vrsss.in and http://localhost:4200).
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()
    // The live connection asks for it.
    .AllowCredentials()));

// Controllers, errors and the description that Swagger shows.
builder.Services.AddApiControllers();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddApiDocument();

var app = builder.Build();

// Behind a proxy on the same server, limits and https then see the visitor and not the proxy.
app.UseForwardedHeaders(new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto });

app.UseExceptionHandler(_ => { });

if (app.Environment.IsDevelopment())
{
    // Swagger: opens at http://localhost:5047/swagger when the API runs. The live server does not show it.
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUI(options =>
    {
        options.DocumentTitle = "VRSSS API";
        options.SwaggerEndpoint("/openapi/v1.json", "VRSSS API");
    });
    app.MapGet("/", () => Results.Redirect("/swagger")).AllowAnonymous().ExcludeFromDescription();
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
app.MapLive();

app.Run();

/// <summary>Visible, so that the automated tests can start the API.</summary>
public partial class Program;
