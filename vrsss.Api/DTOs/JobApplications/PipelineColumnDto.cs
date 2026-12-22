namespace vrsss.Api.DTOs.JobApplications;

/// <summary>One status of the pipeline with its newest candidates.</summary>
public class PipelineColumnDto
{
    public string StatusName { get; set; } = "";

    /// <summary>All candidates in the column; the items stop at a limit.</summary>
    public int Total { get; set; }
    public List<JobApplicationDto> Items { get; set; } = [];
}
