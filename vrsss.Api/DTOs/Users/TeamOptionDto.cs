namespace vrsss.Api.DTOs.Users;

/// <summary>A team member in a dropdown: no email, access or password.</summary>
public class TeamOptionDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
}
