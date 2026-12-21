using vrsss.Api.DTOs.JobApplications;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface IJobApplicationFactory
{
    /// <param name="candidateId">The signed-in candidate, or null.</param>
    /// <param name="statusName">The first application status, or empty when none is set up.</param>
    JobApplication Create(SubmitJobApplicationDto dto, int? jobId, byte[] resume, int? candidateId, string statusName);
}
