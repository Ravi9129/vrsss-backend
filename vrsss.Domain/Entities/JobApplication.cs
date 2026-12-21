using vrsss.Domain.Common;

namespace vrsss.Domain.Entities;

public class JobApplication : BaseEntity
{
    /// <summary>Empty for a general application.</summary>
    public int? JobId { get; set; }
    public Job? Job { get; set; }

    /// <summary>The role as the applicant saw or typed it.</summary>
    public string RoleTitle { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string MobileNumber { get; set; } = "";
    public string PrimarySkills { get; set; } = "";
    public string SecondarySkills { get; set; } = "";
    public string HighestEducation { get; set; } = "";
    public int CityId { get; set; }
    public City City { get; set; } = null!;

    /// <summary>File name chosen by the applicant.</summary>
    public string ResumeName { get; set; } = "";
    public Resume? Resume { get; set; }
}
