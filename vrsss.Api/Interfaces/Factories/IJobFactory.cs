using vrsss.Api.DTOs.Jobs;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface IJobFactory
{
    Job Create(SaveJobDto dto);
    void Apply(Job job, SaveJobDto dto);
}
