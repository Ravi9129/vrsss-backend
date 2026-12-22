using vrsss.Api.Common.Exceptions;
using vrsss.Api.DTOs.JobMasters;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class JobMasterService : IJobMasterService
{
    private static readonly JobMasterKind[] PublicKinds = [JobMasterKind.Education, JobMasterKind.EnquiryService];

    private readonly IJobMasterRepository _jobMasterRepository;
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IJobMasterFactory _jobMasterFactory;

    public JobMasterService(
        IJobMasterRepository jobMasterRepository,
        IJobApplicationRepository jobApplicationRepository,
        IJobMasterFactory jobMasterFactory)
    {
        _jobApplicationRepository = jobApplicationRepository;
        _jobMasterRepository = jobMasterRepository;
        _jobMasterFactory = jobMasterFactory;
    }

    public async Task<List<JobMasterDto>> ListAsync(CancellationToken ct) =>
        (await _jobMasterRepository.ListAsync(ct)).ConvertAll(item => item.ToDto());

    public async Task<List<JobMasterDto>> ListPublicAsync(CancellationToken ct) =>
        (await _jobMasterRepository.ListAsync(PublicKinds, ct)).ConvertAll(item => item.ToDto());

    public async Task<JobMasterDto> AddAsync(AddJobMasterDto dto, CancellationToken ct)
    {
        var item = _jobMasterFactory.Create(dto);
        if (await _jobMasterRepository.GetByNameAsync(item.Kind, item.Name, ct) is { } existing)
        {
            return existing.ToDto();
        }

        await _jobMasterRepository.AddAsync(item, ct);
        return item.ToDto();
    }

    public async Task RenameAsync(int jobMasterId, RenameJobMasterDto dto, CancellationToken ct)
    {
        var item = await GetAsync(jobMasterId, ct);
        var oldName = item.Name;
        _jobMasterFactory.Apply(item, dto);
        if (await _jobMasterRepository.GetByNameAsync(item.Kind, item.Name, ct) is { } existing
            && existing.JobMasterId != jobMasterId)
        {
            throw AppException.Conflict("This value is already in the list.");
        }
        await (item.Kind == JobMasterKind.ApplicationStatus
            ? _jobMasterRepository.RenameApplicationStatusAsync(item, oldName, ct)
            : _jobMasterRepository.UpdateAsync(item, ct));
    }

    public async Task DeleteAsync(int jobMasterId, CancellationToken ct)
    {
        var item = await GetAsync(jobMasterId, ct);
        if (item.Kind == JobMasterKind.ApplicationStatus && await _jobApplicationRepository.StatusIsUsedAsync(item.Name, ct))
        {
            throw AppException.Conflict("Some candidates have this status. Move them to another status first.");
        }
        await _jobMasterRepository.DeleteAsync(item, ct);
    }

    private async Task<JobMaster> GetAsync(int jobMasterId, CancellationToken ct) =>
        await _jobMasterRepository.GetByIdAsync(jobMasterId, ct) ?? throw AppException.NotFound("This value no longer exists.");
}
