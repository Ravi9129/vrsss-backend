using vrsss.Application.DTOs.Jobs;
using vrsss.Application.Interfaces.Factories;
using vrsss.Domain.Entities;

namespace vrsss.Application.Factories;

public class JobFactory : IJobFactory
{
    public Job Create(SaveJobDto dto)
    {
        var job = new Job();
        Apply(job, dto);
        return job;
    }

    public void Apply(Job job, SaveJobDto dto)
    {
        job.Title = dto.JobTitle.Trim();
        job.CityId = dto.CityId;
        job.Department = dto.Department.Trim();
        job.EmploymentType = dto.EmploymentType.Trim();
        job.Description = dto.JobDescription.Trim();
        job.Requirements = dto.Requirements.Trim();
        job.Skills = dto.Skills?.Trim() ?? "";
        job.WorkMode = dto.WorkMode?.Trim() ?? "";
        job.Experience = dto.Experience?.Trim() ?? "";
        job.Salary = dto.Salary?.Trim() ?? "";
    }
}
