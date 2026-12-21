using System.ComponentModel.DataAnnotations;
using vrsss.Application.Common.Validation;
using vrsss.Domain.Entities;

namespace vrsss.Application.DTOs;

public record LoginDto([Required] string Email, [Required] string Password);

public record RegisterDto(
    [Required, MaxLength(150)] string FullName,
    [Required, EmailAddress, MaxLength(200)] string Email,
    [Required, StrongPassword] string Password,
    string? BotCheck);

public record RefreshTokenDto([Required] string RefreshToken);

public record ChangePasswordDto([Required] string CurrentPassword, [Required, StrongPassword] string NewPassword);

public record LoginUserDto(
    int Id,
    string FullName,
    string RoleName,
    bool MustChangePassword,
    IEnumerable<PageAccessDto> PageAccess)
{
    public static LoginUserDto From(User user) => new(
        user.Id,
        user.FullName,
        user.Role.ToString(),
        user.MustChangePassword,
        user.PageAccess.Select(PageAccessDto.From));
}

public record LoginResultDto(string Token, int ExpiresIn, string RefreshToken, LoginUserDto User);
