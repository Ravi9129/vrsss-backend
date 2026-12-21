using System.ComponentModel.DataAnnotations;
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
    [MinLength(8, ErrorMessage = "The password needs at least 8 characters."), MaxLength(100)] string? Password,
    [EnumDataType(typeof(UserRole))] UserRole Role,
    bool IsActive,
    PageAccessDto[] PageAccess);

public record UserDto(
    int Id,
    string FullName,
    string Email,
    string Role,
    string Status,
    IEnumerable<PageAccessDto> PageAccess)
{
    public static UserDto From(User user) => new(
        user.Id,
        user.FullName,
        user.Email,
        user.Role.ToString(),
        user.IsActive ? "ACTIVE" : "INACTIVE",
        user.PageAccess.Select(PageAccessDto.From));
}
