using vrsss.Api.DTOs.Interviews;
using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.DTOs.Jobs;

namespace vrsss.Api.DTOs.MyWork;

/// <summary>What the signed-in team member is responsible for.</summary>
public class MyWorkDto
{
    public List<JobDto> Jobs { get; set; } = [];

    /// <summary>Candidates still in progress, oldest first.</summary>
    public List<JobApplicationDto> Applications { get; set; } = [];
    public List<InterviewDto> Interviews { get; set; } = [];
}
