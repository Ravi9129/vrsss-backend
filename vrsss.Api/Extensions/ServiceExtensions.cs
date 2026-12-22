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
            .AddScoped<IApplicationSubmissionService, ApplicationSubmissionService>()
            .AddScoped<IApplicationRegistrar, ApplicationRegistrar>()
            .AddSingleton<IResumeService, ResumeService>()
            .AddScoped<IContactEnquiryService, ContactEnquiryService>()
            .AddScoped<IClientService, ClientService>()
            .AddScoped<IInterviewService, InterviewService>()
            .AddSingleton<IWorkflowOptionService, WorkflowOptionService>()
            .AddScoped<ICandidateAccountService, CandidateAccountService>()
            .AddScoped<ICandidateApplicationService, CandidateApplicationService>()
            .AddScoped<ISignInService, SignInService>()
            .AddScoped<IApplicationNoteService, ApplicationNoteService>()
            .AddScoped<IRecruiterService, RecruiterService>()
            .AddScoped<IApplicationNotifier, ApplicationNotifier>()
            .AddScoped<IInterviewNotifier, InterviewNotifier>()
            .AddScoped<IOfferNotifier, OfferNotifier>()
            .AddScoped<IJobAlertService, JobAlertService>()
            .AddScoped<IPasswordResetService, PasswordResetService>()
            .AddScoped<IInterviewScorecardService, InterviewScorecardService>()
            .AddScoped<IOfferService, OfferService>()
            .AddScoped<ICandidateInterviewService, CandidateInterviewService>()
            .AddScoped<ICandidateResumeService, CandidateResumeService>()
            .AddScoped<ISavedJobService, SavedJobService>()
            .AddScoped<IMyWorkService, MyWorkService>()
            .AddScoped<IDashboardService, DashboardService>()
            .AddScoped<IReportService, ReportService>()
            .AddScoped<IActivityLogService, ActivityLogService>()
            .AddScoped<IMeetingService, MeetingService>()
            .AddScoped<IEmailQueueService, EmailQueueService>()
            .AddSingleton<ILiveUpdateService, LiveUpdateService>()
            .AddSingleton<IEmailSender, SmtpEmailSender>();
}
