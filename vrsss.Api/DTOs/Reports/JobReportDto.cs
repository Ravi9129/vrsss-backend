namespace vrsss.Api.DTOs.Reports;

public class JobReportDto
{
    /// <summary>Empty for general applications.</summary>
    public int? JobId { get; set; }
    public string JobTitle { get; set; } = "";
    public string ClientName { get; set; } = "";
    public int Openings { get; set; }
    public int Applications { get; set; }
    public int Hired { get; set; }
    public int Withdrawn { get; set; }
    public double? AverageDaysToHire { get; set; }

    /// <summary>How many candidates are in each status, without the withdrawn ones.</summary>
    public Dictionary<string, int> StatusCounts { get; set; } = [];
}
