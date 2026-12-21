using Microsoft.AspNetCore.Mvc;
using vrsss.Domain.Enums;

namespace vrsss.Api.Filters;

/// <summary>Marks an endpoint with the access it needs. <see cref="AccessFilter"/> does the check.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequireAccessAttribute : TypeFilterAttribute
{
    public RequireAccessAttribute(string? page = null, AccessAction action = AccessAction.Read)
        : base(typeof(AccessFilter))
    {
        Arguments = [new AccessRequirement(page, action)];
    }
}
