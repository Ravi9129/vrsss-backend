using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.JobMasters;

public class JobMasterDto
{
    public int JobMasterId { get; set; }
    public JobMasterKind Kind { get; set; }
    public string Name { get; set; } = "";
}
