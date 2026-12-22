using Microsoft.AspNetCore.Mvc;

namespace vrsss.Api.Filters;

/// <summary>Marks an endpoint for signed-in candidates. <see cref="CandidateFilter"/> does the check.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireCandidateAttribute : TypeFilterAttribute
{
    public RequireCandidateAttribute()
        : base(typeof(CandidateFilter))
    {
    }
}
