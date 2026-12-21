using vrsss.Application.DTOs;
using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Factories;

public interface IApplicationFactory
{
    JobApplication Create(SubmitApplicationDto dto, int? jobId, string resumeFile);
}
