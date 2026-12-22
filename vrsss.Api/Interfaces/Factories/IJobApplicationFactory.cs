using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface IJobApplicationFactory
{
    /// <param name="candidate">The signed-in candidate, or null.</param>
    JobApplication Create(SubmitJobApplicationDto dto, int? jobId, byte[] resume, Candidate? candidate);

    /// <summary>Copies the profile as it is now; later changes to it do not touch the application.</summary>
    JobApplication CreateFromProfile(Candidate candidate, CandidateResume resume, Job job);
}
