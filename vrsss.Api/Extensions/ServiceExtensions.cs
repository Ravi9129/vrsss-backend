using vrsss.Api.Interfaces.Services;
using vrsss.Api.Services;

namespace vrsss.Api.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services) =>
        services
            .AddScoped<IAuthService, AuthService>()
            .AddScoped<IUserSessionService, UserSessionService>()
            .AddScoped<IAccountService, AccountService>()
            .AddScoped<IUserService, UserService>()
            .AddScoped<ICityService, CityService>()
            .AddScoped<IJobMasterService, JobMasterService>()
            .AddScoped<IJobService, JobService>()
            .AddScoped<IJobApplicationService, JobApplicationService>()
            .AddSingleton<IResumeService, ResumeService>()
            .AddScoped<IContactEnquiryService, ContactEnquiryService>()
            .AddScoped<IClientService, ClientService>()
            .AddScoped<IInterviewService, InterviewService>()
            .AddSingleton<IWorkflowOptionService, WorkflowOptionService>()
            .AddScoped<ICandidateAccountService, CandidateAccountService>()
            .AddScoped<ICandidateApplicationService, CandidateApplicationService>()
            .AddScoped<ISignInService, SignInService>();
}
