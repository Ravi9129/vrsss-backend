namespace vrsss.Application.DTOs.Users;

public class UserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTimeOffset? LastLoginAt { get; set; }
    public List<PageAccessDto> PageAccess { get; set; } = [];
}
