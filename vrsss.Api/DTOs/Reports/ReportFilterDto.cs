using vrsss.Api.Common.Validation;

namespace vrsss.Api.DTOs.Reports;

public class ReportFilterDto
{
    /// <summary>First and last day, both included. Empty means no limit.</summary>
    [UsualDate]
    public DateOnly? From { get; set; }

    [UsualDate]
    public DateOnly? To { get; set; }
}
