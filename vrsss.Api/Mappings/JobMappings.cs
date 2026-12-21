using vrsss.Api.DTOs.Jobs;
using vrsss.Api.Entities;

namespace vrsss.Api.Mappings;

public static class JobMappings
{
    public static JobDto ToDto(this Job job) => new()
    {
        JobId = job.JobId,
        JobCode = Job.ToCode(job.JobId),
        JobTitle = job.Title,
        CityId = job.CityId,
        CityName = job.City.Name,
        ClientId = job.ClientId,
        ClientName = job.Client?.Name ?? "",
        Openings = job.Openings,
        Department = job.Department,
        EmploymentType = job.EmploymentType,
        JobDescription = job.Description,
        Requirements = job.Requirements,
        Skills = job.Skills,
        WorkMode = job.WorkMode,
        Experience = job.Experience,
        Salary = job.Salary,
        PostedAt = job.CreatedAt
    };
}
