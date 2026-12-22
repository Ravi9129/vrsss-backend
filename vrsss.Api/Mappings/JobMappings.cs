using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Jobs;
using vrsss.Api.Entities;

namespace vrsss.Api.Mappings;

public static class JobMappings
{
    public static JobDto ToDto(this Job job, JobProgress? progress = null) => new()
    {
        JobId = job.JobId,
        JobCode = Job.ToCode(job.JobId),
        JobTitle = job.Title,
        CityId = job.CityId,
        CityName = job.City.Name,
        ClientId = job.ClientId,
        ClientName = job.Client?.Name ?? "",
        Openings = job.Openings,
        Applicants = progress?.Applicants ?? 0,
        Hired = progress?.Hired ?? 0,
        Status = job.Status,
        LastDate = job.LastDate,
        IsAcceptingApplications = job.AcceptsApplications(IndiaTime.Today()),
        RecruiterId = job.RecruiterId,
        RecruiterName = job.Recruiter?.FullName ?? "",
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

    public static PublicJobDto ToPublicDto(this Job job) => new()
    {
        JobId = job.JobId,
        JobCode = Job.ToCode(job.JobId),
        JobTitle = job.Title,
        CityName = job.City.Name,
        Department = job.Department,
        EmploymentType = job.EmploymentType,
        JobDescription = job.Description,
        Requirements = job.Requirements,
        Skills = job.Skills,
        WorkMode = job.WorkMode,
        Experience = job.Experience,
        Salary = job.Salary,
        LastDate = job.LastDate,
        PostedAt = job.CreatedAt
    };

    public static JobOptionDto ToOptionDto(this Job job) =>
        new() { JobId = job.JobId, JobCode = Job.ToCode(job.JobId), JobTitle = job.Title };
}
