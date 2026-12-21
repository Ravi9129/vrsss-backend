using vrsss.Application.DTOs.Auth;
using vrsss.Application.DTOs.Users;
using vrsss.Domain.Entities;

namespace vrsss.Application.Mappings;

public static class UserMappings
{
    public static UserDto ToDto(this User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role.ToString(),
        Status = user.Status.ToString().ToUpperInvariant(),
        LastLoginAt = user.LastLoginAt,
        PageAccess = user.PageAccess.ConvertAll(ToDto)
    };

    public static LoginUserDto ToLoginDto(this User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        RoleName = user.Role.ToString(),
        MustChangePassword = user.MustChangePassword,
        PageAccess = user.PageAccess.ConvertAll(ToDto)
    };

    public static PageAccessDto ToDto(this PageAccess access) => new()
    {
        Page = access.Page,
        Read = access.Read,
        Write = access.Write,
        Delete = access.Delete
    };
}
