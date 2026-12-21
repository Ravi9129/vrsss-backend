using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Users;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Security;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserSessionService _userSessionService;
    private readonly IUserFactory _userFactory;
    private readonly ICandidateRepository _candidateRepository;
    private readonly IPasswordService _passwordService;

    public UserService(
        IUserRepository userRepository,
        IUserSessionService userSessionService,
        IUserFactory userFactory,
        ICandidateRepository candidateRepository,
        IPasswordService passwordService)
    {
        _candidateRepository = candidateRepository;
        _passwordService = passwordService;
        _userRepository = userRepository;
        _userSessionService = userSessionService;
        _userFactory = userFactory;
    }

    public async Task<List<UserDto>> ListAsync(CancellationToken ct) =>
        (await _userRepository.ListAsync(ct)).ConvertAll(user =>
            user.ToDto(_passwordService.IsOldHash(user.Password) ? "" : user.Password));

    public async Task CreateAsync(SaveUserDto dto, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(dto.Password))
        {
            throw AppException.BadRequest("Enter a password for the new user.");
        }

        await EnsureEmailIsFreeAsync(dto.Email, 0, ct);
        await _userRepository.AddAsync(_userFactory.Create(dto), ct);
    }

    public async Task UpdateAsync(int userId, SaveUserDto dto, int currentUserId, CancellationToken ct)
    {
        // An admin who locks themselves out could leave nobody able to manage users.
        if (userId == currentUserId && (dto.Role != UserRole.Admin || !dto.IsActive))
        {
            throw AppException.BadRequest("You cannot remove your own admin access.");
        }

        var user = await GetAsync(userId, ct);
        await EnsureEmailIsFreeAsync(dto.Email, userId, ct);
        _userFactory.Apply(user, dto);
        await _userRepository.UpdateAsync(user, ct);

        // Access is checked on every request, so only these two need a new sign-in.
        if (!dto.IsActive || !string.IsNullOrEmpty(dto.Password))
        {
            await _userSessionService.EndAllAsync(userId, ct);
        }
    }

    public async Task DeleteAsync(int userId, int currentUserId, CancellationToken ct)
    {
        if (userId == currentUserId)
        {
            throw AppException.BadRequest("You cannot delete your own account.");
        }

        await _userRepository.DeleteAsync(await GetAsync(userId, ct), ct);
    }

    private async Task<User> GetAsync(int userId, CancellationToken ct) =>
        await _userRepository.GetByIdAsync(userId, ct) ?? throw AppException.NotFound("This user no longer exists.");

    private async Task EnsureEmailIsFreeAsync(string email, int ownerId, CancellationToken ct)
    {
        var existing = await _userRepository.GetByEmailAsync(User.NormalizeEmail(email), ct);
        if (existing is not null && existing.UserId != ownerId)
        {
            throw AppException.Conflict("Another user already has this email.");
        }
        // One sign-in page serves both, so an email can belong to only one of them.
        if (await _candidateRepository.EmailExistsAsync(User.NormalizeEmail(email), ct))
        {
            throw AppException.Conflict("A candidate already uses this email on the careers site.");
        }
    }
}
