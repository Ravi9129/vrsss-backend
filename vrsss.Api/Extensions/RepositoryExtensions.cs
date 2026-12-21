using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Repositories;

namespace vrsss.Api.Extensions;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services) =>
        services
            .AddScoped<IUserRepository, UserRepository>()
            .AddScoped<IUserSessionRepository, UserSessionRepository>()
            .AddScoped<ICityRepository, CityRepository>()
            .AddScoped<IJobMasterRepository, JobMasterRepository>()
            .AddScoped<IJobRepository, JobRepository>()
            .AddScoped<IJobApplicationRepository, JobApplicationRepository>()
            .AddScoped<IContactEnquiryRepository, ContactEnquiryRepository>()
            .AddScoped<IClientRepository, ClientRepository>()
            .AddScoped<IInterviewRepository, InterviewRepository>()
            .AddScoped<ICandidateRepository, CandidateRepository>();
}
