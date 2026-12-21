using vrsss.Api.DTOs.Auth;
using vrsss.Api.DTOs.Users;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface IUserFactory
{
    User Create(SaveUserDto dto);

    /// <summary>A self-registered member without any access.</summary>
    User CreatePending(RegisterDto dto);

    /// <summary>Keeps the current password when none is given.</summary>
    void Apply(User user, SaveUserDto dto);
}
