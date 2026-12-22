using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.ApplicationNotes;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class ApplicationNoteService : IApplicationNoteService
{
    private readonly IApplicationNoteRepository _applicationNoteRepository;
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IUserRepository _userRepository;
    private readonly IApplicationNoteFactory _applicationNoteFactory;

    public ApplicationNoteService(
        IApplicationNoteRepository applicationNoteRepository,
        IJobApplicationRepository jobApplicationRepository,
        IUserRepository userRepository,
        IApplicationNoteFactory applicationNoteFactory)
    {
        _applicationNoteRepository = applicationNoteRepository;
        _jobApplicationRepository = jobApplicationRepository;
        _userRepository = userRepository;
        _applicationNoteFactory = applicationNoteFactory;
    }

    public async Task<List<ApplicationNoteDto>> ListAsync(int jobApplicationId, CancellationToken ct)
    {
        await EnsureApplicationExistsAsync(jobApplicationId, ct);
        return (await _applicationNoteRepository.ListAsync(jobApplicationId, ct)).ConvertAll(note => note.ToDto());
    }

    public async Task<ApplicationNoteDto> AddAsync(int jobApplicationId, AddApplicationNoteDto dto, int userId, CancellationToken ct)
    {
        await EnsureApplicationExistsAsync(jobApplicationId, ct);
        var author = await _userRepository.GetByIdAsync(userId, ct) ?? throw AppException.Unauthorized("Please sign in again.");
        var note = _applicationNoteFactory.Create(dto, jobApplicationId, author.FullName);
        await _applicationNoteRepository.AddAsync(note, ct);
        return note.ToDto();
    }

    private async Task EnsureApplicationExistsAsync(int jobApplicationId, CancellationToken ct)
    {
        if (!await _jobApplicationRepository.ExistsAsync(jobApplicationId, ct))
        {
            throw AppException.NotFound("This application no longer exists.");
        }
    }
}
