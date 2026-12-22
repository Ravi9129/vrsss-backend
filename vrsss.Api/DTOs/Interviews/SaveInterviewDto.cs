using System.ComponentModel.DataAnnotations;
using vrsss.Api.Common.Validation;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Interviews;

public class SaveInterviewDto
{
    public int JobApplicationId { get; set; }

    [Required(ErrorMessage = "Enter the round, such as Technical round 1.")]
    [MaxLength(100)]
    public string Round { get; set; } = "";

    [UsualDate(ErrorMessage = "Choose the date and time of the interview.")]
    public DateTimeOffset ScheduledAt { get; set; }

    [Range(15, 480, ErrorMessage = "Duration must be between 15 and 480 minutes.")]
    public int DurationMinutes { get; set; } = 30;

    [Required(ErrorMessage = "Select how the interview takes place.")]
    [MaxLength(50)]
    public string Mode { get; set; } = "";

    [Required(ErrorMessage = "Enter the interviewer.")]
    [MaxLength(150)]
    public string Interviewer { get; set; } = "";

    [MaxLength(500)]
    public string? MeetingDetails { get; set; }

    /// <summary>Makes a link to the VRSSS video room for this interview.</summary>
    public bool UseVideoRoom { get; set; }

    [EnumDataType(typeof(InterviewStatus), ErrorMessage = "Select a status.")]
    public InterviewStatus Status { get; set; }

    [MaxLength(2000)]
    public string? Feedback { get; set; }
}
