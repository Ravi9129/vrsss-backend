using Microsoft.EntityFrameworkCore;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.ContactEnquiries;
using vrsss.Api.DTOs.Dashboard;
using vrsss.Api.DTOs.Interviews;
using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.DTOs.Jobs;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class DashboardService : IDashboardService
{
    private const int LatestCount = 5;

    private readonly IUserRepository _userRepository;
    private readonly IDashboardRepository _dashboardRepository;
    private readonly IJobService _jobService;
    private readonly IJobApplicationService _jobApplicationService;
    private readonly IContactEnquiryService _contactEnquiryService;
    private readonly IInterviewService _interviewService;

    public DashboardService(
        IUserRepository userRepository,
        IDashboardRepository dashboardRepository,
        IJobService jobService,
        IJobApplicationService jobApplicationService,
        IContactEnquiryService contactEnquiryService,
        IInterviewService interviewService)
    {
        _userRepository = userRepository;
        _dashboardRepository = dashboardRepository;
        _jobService = jobService;
        _jobApplicationService = jobApplicationService;
        _contactEnquiryService = contactEnquiryService;
        _interviewService = interviewService;
    }

    public async Task<DashboardDto> GetAsync(int userId, CancellationToken ct)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct) ?? throw AppException.Unauthorized("Please sign in again.");
        var weekAgo = DateTimeOffset.UtcNow.AddDays(-7);
        var dashboard = new DashboardDto();
        if (user.Can(AdminPages.Jobs, AccessAction.Read))
        {
            dashboard.Jobs = await _dashboardRepository.CountJobsAsync(weekAgo, ct);
            var openJobs = new JobFilterDto { PageSize = LatestCount, Status = JobStatus.Open };
            dashboard.LatestJobs = (await _jobService.ListAsync(openJobs, ct)).Items;
        }
        if (user.Can(AdminPages.Candidates, AccessAction.Read))
        {
            dashboard.Applications = await _dashboardRepository.CountApplicationsAsync(weekAgo, ct);
            var latest = new JobApplicationFilterDto { PageSize = LatestCount };
            dashboard.LatestApplications = (await _jobApplicationService.ListAsync(latest, ct)).Items;
        }
        if (user.Can(AdminPages.Enquiries, AccessAction.Read))
        {
            dashboard.Enquiries = await _dashboardRepository.CountEnquiriesAsync(weekAgo, ct);
            var latest = new ContactEnquiryFilterDto { PageSize = LatestCount };
            dashboard.LatestEnquiries = (await _contactEnquiryService.ListAsync(latest, ct)).Items;
        }
        if (user.Can(AdminPages.Clients, AccessAction.Read))
        {
            dashboard.Clients = await _dashboardRepository.CountClientsAsync(ct);
        }
        if (user.Can(AdminPages.Interviews, AccessAction.Read))
        {
            var counts = await _interviewService.CountAsync(ct);
            dashboard.Interviews = new DashboardCountDto { Total = counts.Upcoming, Part = counts.Today };
            var next = new InterviewFilterDto { PageSize = LatestCount, View = InterviewView.Upcoming };
            dashboard.NextInterviews = (await _interviewService.ListAsync(next, ct)).Items;
        }
        if (user.Role == UserRole.Admin)
        {
            dashboard.Team = await _dashboardRepository.CountTeamAsync(ct);
        }
        return dashboard;
    }
}
