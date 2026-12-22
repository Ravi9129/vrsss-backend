using vrsss.Api.DTOs.WorkflowOptions;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

/// <summary>Reads the steps from the enums, so adding a step in C# is enough for the website to show it.</summary>
public class WorkflowOptionService : IWorkflowOptionService
{
    public WorkflowOptionsDto Get() => new()
    {
        ClientStatuses = [.. Enum.GetNames<ClientStatus>()],
        InterviewStatuses = [.. Enum.GetNames<InterviewStatus>()],
        EnquiryStatuses = [.. Enum.GetNames<EnquiryStatus>()],
        JobStatuses = [.. Enum.GetNames<JobStatus>()],
        OfferStatuses = [.. Enum.GetNames<OfferStatus>()],
        Recommendations = [.. Enum.GetNames<Recommendation>()],
        ApplicationOutcomes = [.. Enum.GetNames<ApplicationOutcome>()]
    };
}
