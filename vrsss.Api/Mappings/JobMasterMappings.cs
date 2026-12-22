using vrsss.Api.DTOs.JobMasters;
using vrsss.Api.Entities;

namespace vrsss.Api.Mappings;

public static class JobMasterMappings
{
    public static JobMasterDto ToDto(this JobMaster item) => new()
    {
        JobMasterId = item.JobMasterId,
        Kind = item.Kind,
        Name = item.Name,
        Outcome = item.Outcome
    };
}
