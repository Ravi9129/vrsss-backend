using vrsss.Application.DTOs.Auth;
using vrsss.Application.DTOs.Users;
using vrsss.Application.Interfaces.External;
using vrsss.Application.Interfaces.Factories;
using vrsss.Domain.Entities;
using vrsss.Domain.Enums;

namespace vrsss.Application.Factories;

/// <summary>Builds users from form data: cleans the values, hashes the password and fixes page access.</summary>
public class UserFactory : IUserFactory
{
    private readonly IPasswordService _passwords;

    public UserFactory(IPasswordService passwords)
    {
        _passwords = passwords;
    }

    public User Create(SaveUserDto dto)
    {
        var user = new User();
        Apply(user, dto);
        return user;
    }

    public User CreatePending(RegisterDto dto)
    {
        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = User.NormalizeEmail(dto.Email),
            Role = UserRole.Member,
            Status = UserStatus.Pending
        };
        user.SetPassword(_passwords.Hash(dto.Password), mustChange: false);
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
            user.SetPassword(_passwords.Hash(dto.Password), dto.MustChangePassword);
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
