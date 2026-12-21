using vrsss.Application.DTOs.Jobs;
using vrsss.Domain.Entities;

namespace vrsss.Application.Mappings;

public static class JobMappings
{
    public static JobDto ToDto(this Job job) => new()
    {
        Id = job.Id,
        JobCode = Job.ToCode(job.Id),
        JobTitle = job.Title,
        CityId = job.CityId,
        CityName = job.City.Name,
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
