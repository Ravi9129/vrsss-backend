using vrsss.Application.DTOs.Applications;
using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Factories;

public interface IApplicationFactory
{
    JobApplication Create(SubmitApplicationDto dto, int? jobId, byte[] resume);
}
