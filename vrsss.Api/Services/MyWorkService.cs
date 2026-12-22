using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.MyWork;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class MyWorkService : IMyWorkService
{
    private readonly IUserRepository _userRepository;
    private readonly IJobRepository _jobRepository;
    private readonly IJobService _jobService;
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IInterviewRepository _interviewRepository;
    private readonly IJobMasterRepository _jobMasterRepository;

    public MyWorkService(
        IUserRepository userRepository,
        IJobRepository jobRepository,
        IJobService jobService,
        IJobApplicationRepository jobApplicationRepository,
        IInterviewRepository interviewRepository,
        IJobMasterRepository jobMasterRepository)
    {
        _userRepository = userRepository;
        _jobRepository = jobRepository;
        _jobService = jobService;
        _jobApplicationRepository = jobApplicationRepository;
        _interviewRepository = interviewRepository;
        _jobMasterRepository = jobMasterRepository;
    }

    public async Task<MyWorkDto> GetAsync(int userId, CancellationToken ct)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct) ?? throw AppException.Unauthorized("Please sign in again.");
        var work = new MyWorkDto();
        if (user.Can(AdminPages.Jobs, AccessAction.Read))
        {
            work.Jobs = await _jobService.CountProgressAsync(await _jobRepository.ListForRecruiterAsync(userId, ct), ct);
        }
        if (user.Can(AdminPages.Candidates, AccessAction.Read))
        {
            var finalStatusNames = (await _jobMasterRepository.ListAsync([JobMasterKind.ApplicationStatus], ct))
                .Where(status => status.Outcome != ApplicationOutcome.InProgress).Select(status => status.Name).ToList();
            work.Applications = (await _jobApplicationRepository.ListForRecruiterAsync(userId, finalStatusNames, ct))
                .ConvertAll(application => application.ToDto());
        }
        if (user.Can(AdminPages.Interviews, AccessAction.Read))
        {
            work.Interviews = (await _interviewRepository.ListForRecruiterAsync(userId, user.FullName, ct))
                .ConvertAll(interview => interview.ToDto());
        }
        return work;
    }
}
