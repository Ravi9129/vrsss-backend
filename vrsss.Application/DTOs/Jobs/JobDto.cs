namespace vrsss.Application.DTOs.Jobs;

public class JobDto
{
    public int Id { get; set; }
    public string JobCode { get; set; } = "";
    public string JobTitle { get; set; } = "";
    public int CityId { get; set; }
    public string CityName { get; set; } = "";
    public string Department { get; set; } = "";
    public string EmploymentType { get; set; } = "";
    public string JobDescription { get; set; } = "";
    public string Requirements { get; set; } = "";
    public string Skills { get; set; } = "";
    public string WorkMode { get; set; } = "";
    public string Experience { get; set; } = "";
    public string Salary { get; set; } = "";
    public DateTimeOffset PostedAt { get; set; }
}
