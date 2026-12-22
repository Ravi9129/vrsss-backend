using vrsss.Api.Data;
using vrsss.Api.Interfaces.Data;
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
            .AddScoped<ICandidateRepository, CandidateRepository>()
            .AddScoped<IApplicationNoteRepository, ApplicationNoteRepository>()
            .AddScoped<ICandidateResumeRepository, CandidateResumeRepository>()
            .AddScoped<ISavedJobRepository, SavedJobRepository>()
            .AddScoped<IInterviewScorecardRepository, InterviewScorecardRepository>()
            .AddScoped<IInterviewAttendanceRepository, InterviewAttendanceRepository>()
            .AddScoped<IOfferRepository, OfferRepository>()
            .AddScoped<IEmailMessageRepository, EmailMessageRepository>()
            .AddScoped<IPasswordResetRepository, PasswordResetRepository>()
            .AddScoped<IActivityLogRepository, ActivityLogRepository>()
            .AddScoped<IDashboardRepository, DashboardRepository>()
            .AddScoped<IReportRepository, ReportRepository>()
            .AddScoped<IDatabaseLock, DatabaseLock>();
}
