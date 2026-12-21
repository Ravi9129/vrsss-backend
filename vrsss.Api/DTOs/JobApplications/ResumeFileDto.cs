namespace vrsss.Api.DTOs.JobApplications;

public class ResumeFileDto
{
    public string FileName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public byte[] Content { get; set; } = [];
}
