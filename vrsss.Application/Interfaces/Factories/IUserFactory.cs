using vrsss.Application.DTOs.Auth;
using vrsss.Application.DTOs.Users;
using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Factories;

public interface IUserFactory
{
    User Create(SaveUserDto dto);

    /// <summary>A self-registered member without any access.</summary>
    User CreatePending(RegisterDto dto);

    /// <summary>Keeps the current password when none is given.</summary>
    void Apply(User user, SaveUserDto dto);
}
