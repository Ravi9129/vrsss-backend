using System.ComponentModel.DataAnnotations;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Interviews;

public class SaveInterviewScorecardDto
{
    [Range(1, 5, ErrorMessage = "Rate technical skills from 1 to 5.")]
    public int TechnicalRating { get; set; }

    [Range(1, 5, ErrorMessage = "Rate communication from 1 to 5.")]
    public int CommunicationRating { get; set; }

    [Range(1, 5, ErrorMessage = "Rate problem solving from 1 to 5.")]
    public int ProblemSolvingRating { get; set; }

    [Required(ErrorMessage = "Select a recommendation.")]
    [EnumDataType(typeof(Recommendation), ErrorMessage = "Select a recommendation.")]
    public Recommendation? Recommendation { get; set; }

    [MaxLength(2000)]
    public string? Comment { get; set; }
}
