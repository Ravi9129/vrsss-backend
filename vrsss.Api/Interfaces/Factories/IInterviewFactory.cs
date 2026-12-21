using vrsss.Api.DTOs.Interviews;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface IInterviewFactory
{
    Interview Create(SaveInterviewDto dto);
    void Apply(Interview interview, SaveInterviewDto dto);
}
