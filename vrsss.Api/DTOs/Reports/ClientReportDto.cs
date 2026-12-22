namespace vrsss.Api.DTOs.Reports;

public class ClientReportDto
{
    public string ClientName { get; set; } = "";
    public int Jobs { get; set; }
    public int Applications { get; set; }
    public int Hired { get; set; }
}
