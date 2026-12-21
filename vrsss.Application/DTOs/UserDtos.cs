using System.ComponentModel.DataAnnotations;
using vrsss.Application.Common.Validation;
using vrsss.Domain.Entities;
using vrsss.Domain.Enums;

namespace vrsss.Application.DTOs;

public record PageAccessDto(string Page, bool Read, bool Write, bool Delete)
{
    public static PageAccessDto From(PageAccess item) => new(item.Page, item.Read, item.Write, item.Delete);
}

public record SaveUserDto(
    [Required, MaxLength(150)] string FullName,
    [Required, EmailAddress, MaxLength(200)] string Email,
    [StrongPassword] string? Password,
    [EnumDataType(typeof(UserRole))] UserRole Role,
    bool IsActive,
    bool MustChangePassword,
    PageAccessDto[] PageAccess);

public record UserDto(
    int Id,
    string FullName,
    string Email,
    string Role,
    string Status,
    DateTimeOffset? LastLoginAt,
    IEnumerable<PageAccessDto> PageAccess)
{
    public static UserDto From(User user) => new(
        user.Id,
        user.FullName,
        user.Email,
        user.Role.ToString(),
        user.Status.ToString().ToUpperInvariant(),
        user.LastLoginAt,
        user.PageAccess.Select(PageAccessDto.From));
}
