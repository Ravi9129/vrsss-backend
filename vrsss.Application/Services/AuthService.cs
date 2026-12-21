using vrsss.Application.Common.Exceptions;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.External;
using vrsss.Application.Interfaces.Repositories;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;

namespace vrsss.Application.Services;

public class AuthService(IUserRepository users, IPasswordService passwords, ITokenService tokens) : IAuthService
{
    public async Task<LoginResultDto> LoginAsync(LoginDto dto, CancellationToken ct)
    {
        var user = await users.GetByEmailAsync(User.NormalizeEmail(dto.Email), ct);
        if (user is null || !user.IsActive || !passwords.Verify(user.PasswordHash, dto.Password))
        {
            throw AppException.Unauthorized("The email or password is not correct.");
        }

        var token = tokens.Create(user);
        return new LoginResultDto(token.Value, token.ExpiresInSeconds, LoginUserDto.From(user));
    }
}
