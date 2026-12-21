using vrsss.Api.DTOs.Applications;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface IApplicationFactory
{
    JobApplication Create(SubmitApplicationDto dto, int? jobId, byte[] resume);
}
