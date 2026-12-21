using vrsss.Api.DTOs.JobMasters;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

public class JobMasterFactory : IJobMasterFactory
{
    public JobMaster Create(AddJobMasterDto dto) => new() { Kind = dto.Kind!.Value, Name = dto.Name.Trim() };

    public void Apply(JobMaster item, RenameJobMasterDto dto) => item.Name = dto.Name.Trim();
}
