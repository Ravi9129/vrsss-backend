using System.ComponentModel.DataAnnotations;
using vrsss.Api.Common.Validation;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Candidates;

public class RespondToInterviewDto
{
    [Required(ErrorMessage = "Confirm the interview or ask for another time.")]
    [EnumDataType(typeof(InterviewResponse))]
    public InterviewResponse? Response { get; set; }

    /// <summary>Needed when asking for another time.</summary>
    [UsualDate]
    public DateTimeOffset? RequestedTime { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }
}
