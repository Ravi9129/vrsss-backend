using Microsoft.AspNetCore.Mvc.Filters;
using vrsss.Api.Common.Exceptions;
using vrsss.Api.Extensions;
using vrsss.Api.Interfaces.Repositories;

namespace vrsss.Api.Filters;

/// <summary>Checks in the database that the candidate's account still exists and is active.</summary>
public class CandidateFilter : IAsyncAuthorizationFilter
{
    private readonly ICandidateRepository _candidateRepository;

    public CandidateFilter(ICandidateRepository candidateRepository)
    {
        _candidateRepository = candidateRepository;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var http = context.HttpContext;
        if (http.User.CandidateId() is not { } candidateId
            || await _candidateRepository.GetActiveAsync(candidateId, http.RequestAborted) is null)
        {
            throw AppException.Unauthorized("Please sign in again.");
        }
    }
}
