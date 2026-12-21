using vrsss.Api.DTOs.JobMasters;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface IJobMasterFactory
{
    JobMaster Create(AddJobMasterDto dto);
    void Apply(JobMaster item, RenameJobMasterDto dto);
}
