using vrsss.Application.DTOs.Users;

namespace vrsss.Application.DTOs.Auth;

public class LoginUserDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string RoleName { get; set; } = "";
    public bool MustChangePassword { get; set; }
    public List<PageAccessDto> PageAccess { get; set; } = [];
}
