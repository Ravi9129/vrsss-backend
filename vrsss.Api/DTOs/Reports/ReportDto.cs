namespace vrsss.Api.DTOs.Reports;

/// <summary>Hiring numbers of the applications received in a period.</summary>
public class ReportDto
{
    /// <summary>The statuses of the pipeline in order, as columns.</summary>
    public List<string> StatusNames { get; set; } = [];
    public int Applications { get; set; }
    public int Hired { get; set; }
    public int Rejected { get; set; }
    public int Withdrawn { get; set; }

    /// <summary>From the application to the hire; empty without a hire.</summary>
    public double? AverageDaysToHire { get; set; }
    public List<JobReportDto> Jobs { get; set; } = [];
    public List<ClientReportDto> Clients { get; set; } = [];
}
