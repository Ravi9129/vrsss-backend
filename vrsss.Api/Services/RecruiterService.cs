using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.Users;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class RecruiterService : IRecruiterService
{
    private readonly IUserRepository _userRepository;

    public RecruiterService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<TeamOptionDto>> ListAsync(CancellationToken ct) =>
        (await _userRepository.ListAsync(ct)).Where(user => user.Status == UserStatus.Active)
            .Select(user => user.ToOptionDto()).ToList();

    public async Task EnsureExistsAsync(int? recruiterId, CancellationToken ct)
    {
        if (recruiterId is { } id && await FindActiveAsync(id, ct) is null)
        {
            throw AppException.BadRequest("Select a recruiter from the list.");
        }
    }

    public async Task<string?> FindEmailAsync(JobApplication application, CancellationToken ct) =>
        (application.RecruiterId ?? application.Job?.RecruiterId) is { } id ? (await FindActiveAsync(id, ct))?.Email : null;

    private async Task<User?> FindActiveAsync(int userId, CancellationToken ct) =>
        await _userRepository.GetByIdAsync(userId, ct) is { Status: UserStatus.Active } user ? user : null;
}
