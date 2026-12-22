namespace vrsss.Api.DTOs.Jobs;

/// <summary>The values that the open jobs have, for the filters of the careers page.</summary>
public class PublicJobOptionsDto
{
    public List<string> JobTitles { get; set; } = [];
    public List<string> Departments { get; set; } = [];
    public List<string> CityNames { get; set; } = [];
    public List<string> WorkModes { get; set; } = [];
    public List<string> Experiences { get; set; } = [];
}
