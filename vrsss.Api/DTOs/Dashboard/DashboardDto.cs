using vrsss.Api.DTOs.ContactEnquiries;
using vrsss.Api.DTOs.Interviews;
using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.DTOs.Jobs;

namespace vrsss.Api.DTOs.Dashboard;

/// <summary>The overview. A part is empty when the user may not open its page.</summary>
public class DashboardDto
{
    public DashboardCountDto? Jobs { get; set; }
    public DashboardCountDto? Applications { get; set; }
    public DashboardCountDto? Enquiries { get; set; }
    public DashboardCountDto? Clients { get; set; }
    public DashboardCountDto? Interviews { get; set; }
    public DashboardCountDto? Team { get; set; }
    public List<JobDto> LatestJobs { get; set; } = [];
    public List<JobApplicationDto> LatestApplications { get; set; } = [];
    public List<ContactEnquiryDto> LatestEnquiries { get; set; } = [];
    public List<InterviewDto> NextInterviews { get; set; } = [];
}
