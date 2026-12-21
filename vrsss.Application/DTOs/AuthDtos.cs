using System.ComponentModel.DataAnnotations;
using vrsss.Domain.Entities;

namespace vrsss.Application.DTOs;

public record LoginDto([Required] string Email, [Required] string Password);

public record LoginUserDto(int Id, string FullName, string RoleName, IEnumerable<PageAccessDto> PageAccess)
{
    public static LoginUserDto From(User user) =>
        new(user.Id, user.FullName, user.Role.ToString(), user.PageAccess.Select(PageAccessDto.From));
}

public record LoginResultDto(string Token, int ExpiresIn, LoginUserDto User);
