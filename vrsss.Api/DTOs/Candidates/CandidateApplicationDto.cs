using vrsss.Api.Entities;

namespace vrsss.Api.DTOs.Candidates;

/// <summary>One application of the signed-in candidate with its status and history.</summary>
public class CandidateApplicationDto
{
    public int JobApplicationId { get; set; }
    public string JobCode { get; set; } = "";
    public string JobTitle { get; set; } = "";
    public string CityName { get; set; } = "";
    public DateTimeOffset SubmittedAt { get; set; }
    public string StatusName { get; set; } = "";
    public DateTimeOffset? StatusUpdatedAt { get; set; }
    public List<ApplicationStatusChangeDto> History { get; set; } = [];
    public DateTimeOffset? WithdrawnAt { get; set; }

    /// <summary>The newest offer, if there is one.</summary>
    public CandidateOfferDto? Offer { get; set; }
    public List<CandidateInterviewDto> Interviews { get; set; } = [];
}
