using vrsss.Api.DTOs.Auth;
using vrsss.Api.DTOs.Users;
using vrsss.Api.Entities;

namespace vrsss.Api.Mappings;

public static class UserMappings
{
    /// <param name="password">The password as typed, or empty for an account that still holds an old hash.</param>
    public static UserDto ToDto(this User user, string password) => new()
    {
        Password = password,
        UserId = user.UserId,
        FullName = user.FullName,
        Email = user.Email,
        Role = user.Role.ToString(),
        Status = user.Status.ToString().ToUpperInvariant(),
        LastLoginAt = user.LastLoginAt,
        PageAccess = user.PageAccess.ConvertAll(ToDto)
    };

    public static TeamOptionDto ToOptionDto(this User user) => new() { UserId = user.UserId, FullName = user.FullName };

    public static LoginUserDto ToLoginDto(this User user) => new()
    {
        UserId = user.UserId,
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
