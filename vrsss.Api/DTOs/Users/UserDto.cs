namespace vrsss.Api.DTOs.Users;

public class UserDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";

    /// <summary>Only administrators read this list. Empty until an old account signs in again.</summary>
    public string Password { get; set; } = "";
    public string Role { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTimeOffset? LastLoginAt { get; set; }
    public List<PageAccessDto> PageAccess { get; set; } = [];
}
