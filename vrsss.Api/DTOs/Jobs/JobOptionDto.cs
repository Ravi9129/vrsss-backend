namespace vrsss.Api.DTOs.Jobs;

/// <summary>A job in a dropdown.</summary>
public class JobOptionDto
{
    public int JobId { get; set; }
    public string JobCode { get; set; } = "";
    public string JobTitle { get; set; } = "";
}
