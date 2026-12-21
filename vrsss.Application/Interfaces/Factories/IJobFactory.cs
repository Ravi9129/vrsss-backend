using vrsss.Application.DTOs;
using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Factories;

public interface IJobFactory
{
    Job Create(SaveJobDto dto);
    void Apply(Job job, SaveJobDto dto);
}
