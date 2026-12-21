namespace vrsss.Api.Entities;

public class Job
{
    private const string CodePrefix = "JOB-";
    private const int CodeOffset = 1000;

    public int JobId { get; set; }
    public string Title { get; set; } = "";
    public int CityId { get; set; }
    public City City { get; set; } = null!;

    /// <summary>The company the job is for; empty for an internal VRSSS opening.</summary>
    public int? ClientId { get; set; }
    public Client? Client { get; set; }

    /// <summary>How many people are to be hired.</summary>
    public int Openings { get; set; } = 1;
    public string Department { get; set; } = "";
    public string EmploymentType { get; set; } = "";
    public string Description { get; set; } = "";
    public string Requirements { get; set; } = "";
    public string Skills { get; set; } = "";
    public string WorkMode { get; set; } = "";
    public string Experience { get; set; } = "";
    public string Salary { get; set; } = "";

    /// <summary>Deleted jobs are only hidden, so their applications stay readable.</summary>
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>Public code such as JOB-1003.</summary>
    public static string ToCode(int id) => $"{CodePrefix}{CodeOffset + id}";

    public static int? IdFromCode(string code) =>
        code.StartsWith(CodePrefix, StringComparison.OrdinalIgnoreCase)
        && int.TryParse(code.AsSpan(CodePrefix.Length), out var number)
            ? number - CodeOffset
            : null;
}
