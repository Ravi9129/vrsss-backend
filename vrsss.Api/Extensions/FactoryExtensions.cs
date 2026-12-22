using vrsss.Api.Factories;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Extensions;

public static class FactoryExtensions
{
    public static IServiceCollection AddFactories(this IServiceCollection services) =>
        services
            .AddSingleton<IUserFactory, UserFactory>()
            .AddSingleton<ICityFactory, CityFactory>()
            .AddSingleton<IJobMasterFactory, JobMasterFactory>()
            .AddSingleton<IJobFactory, JobFactory>()
            .AddSingleton<IJobApplicationFactory, JobApplicationFactory>()
            .AddSingleton<IContactEnquiryFactory, ContactEnquiryFactory>()
            .AddSingleton<IClientFactory, ClientFactory>()
            .AddSingleton<IInterviewFactory, InterviewFactory>()
            .AddSingleton<ICandidateFactory, CandidateFactory>()
            .AddSingleton<IApplicationNoteFactory, ApplicationNoteFactory>()
            .AddSingleton<IEmailFactory, EmailFactory>()
            .AddSingleton<IOfferFactory, OfferFactory>()
            .AddSingleton<IInterviewScorecardFactory, InterviewScorecardFactory>()
            .AddSingleton<IActivityLogFactory, ActivityLogFactory>();
}
