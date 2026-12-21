using System.ComponentModel.DataAnnotations;
using vrsss.Domain.Entities;

namespace vrsss.Application.DTOs;

public record SaveJobDto(
    [Required, MaxLength(200)] string JobTitle,
    int CityId,
    [Required, MaxLength(150)] string Department,
    [Required, MaxLength(50)] string EmploymentType,
    [Required] string JobDescription,
    [Required] string Requirements,
    [MaxLength(1000)] string? Skills,
    [MaxLength(50)] string? WorkMode,
    [MaxLength(50)] string? Experience,
    [MaxLength(100)] string? Salary);

public record JobDto(
    int Id,
    string JobCode,
    string JobTitle,
    int CityId,
    string CityName,
    string Department,
    string EmploymentType,
    string JobDescription,
    string Requirements,
    string Skills,
    string WorkMode,
    string Experience,
    string Salary,
    DateTimeOffset PostedAt)
{
    public static JobDto From(Job job) => new(
        job.Id,
        Job.ToCode(job.Id),
        job.Title,
        job.CityId,
        job.City.Name,
        job.Department,
        job.EmploymentType,
        job.Description,
        job.Requirements,
        job.Skills,
        job.WorkMode,
        job.Experience,
        job.Salary,
        job.CreatedAt);
}
