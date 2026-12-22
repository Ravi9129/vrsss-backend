namespace vrsss.Api.DTOs.Interviews;

/// <summary>The numbers on the tabs of the interview list.</summary>
public class InterviewCountsDto
{
    public int Today { get; set; }
    public int Upcoming { get; set; }
    public int Past { get; set; }
    public int All { get; set; }
}
