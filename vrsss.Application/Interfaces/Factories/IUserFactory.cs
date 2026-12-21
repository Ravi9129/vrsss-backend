using vrsss.Application.DTOs;
using vrsss.Domain.Entities;

namespace vrsss.Application.Interfaces.Factories;

public interface IUserFactory
{
    User Create(SaveUserDto dto);

    /// <summary>Keeps the current password when none is given.</summary>
    void Apply(User user, SaveUserDto dto);
}
