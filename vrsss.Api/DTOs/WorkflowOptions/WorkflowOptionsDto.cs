namespace vrsss.Api.DTOs.WorkflowOptions;

/// <summary>
/// The fixed steps of the admin workflows, in order, so the website never keeps its own copy.
/// Application statuses are not here: the team edits them on the Job masters page.
/// </summary>
public class WorkflowOptionsDto
{
    public List<string> ClientStatuses { get; set; } = [];
    public List<string> InterviewStatuses { get; set; } = [];
    public List<string> EnquiryStatuses { get; set; } = [];
    public List<string> JobStatuses { get; set; } = [];
    public List<string> OfferStatuses { get; set; } = [];
    public List<string> Recommendations { get; set; } = [];
    public List<string> ApplicationOutcomes { get; set; } = [];
}
