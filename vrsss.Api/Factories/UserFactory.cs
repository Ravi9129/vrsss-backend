using vrsss.Api.Common.Constants;
using vrsss.Api.DTOs.Auth;
using vrsss.Api.DTOs.Users;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

/// <summary>Builds users from form data: cleans the values, keeps the password as typed and fixes page access.</summary>
public class UserFactory : IUserFactory
{
    public User Create(SaveUserDto dto)
    {
        var user = new User();
        Apply(user, dto);
        return user;
    }

    public void Apply(User user, SaveUserDto dto)
    {
        user.FullName = dto.FullName.Trim();
        user.Email = User.NormalizeEmail(dto.Email);
        user.Role = dto.Role;
        user.Status = dto.IsActive ? UserStatus.Active : UserStatus.Inactive;
        user.PageAccess = dto.PageAccess
            .Where(item => AdminPages.All.Contains(item.Page))
            .DistinctBy(item => item.Page)
            .Select(CreateAccess)
            .ToList();

        if (!string.IsNullOrEmpty(dto.Password))
        {
            user.SetPassword(dto.Password, dto.MustChangePassword);
        }
    }

    private static PageAccess CreateAccess(PageAccessDto dto) => new()
    {
        Page = dto.Page,
        // Nobody can change a page they cannot open.
        Read = dto.Read || dto.Write || dto.Delete,
        Write = dto.Write,
        Delete = dto.Delete
    };
}
