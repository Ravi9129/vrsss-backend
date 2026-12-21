using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.External;
using vrsss.Application.Interfaces.Factories;
using vrsss.Domain.Entities;

namespace vrsss.Application.Factories;

/// <summary>Builds users from form data: cleans the values, hashes the password and fixes page access.</summary>
public class UserFactory(IPasswordService passwords) : IUserFactory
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
        user.IsActive = dto.IsActive;
        user.PageAccess = dto.PageAccess
            .Where(item => AdminPages.All.Contains(item.Page))
            .DistinctBy(item => item.Page)
            .Select(CreateAccess)
            .ToList();

        if (!string.IsNullOrEmpty(dto.Password))
        {
            user.PasswordHash = passwords.Hash(dto.Password);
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
