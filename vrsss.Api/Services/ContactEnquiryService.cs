using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Exceptions;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.ContactEnquiries;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class ContactEnquiryService : IContactEnquiryService
{
    private readonly IContactEnquiryRepository _contactEnquiryRepository;
    private readonly IContactEnquiryFactory _contactEnquiryFactory;
    private readonly IUserRepository _userRepository;
    private readonly IEmailFactory _emailFactory;
    private readonly IEmailMessageRepository _emailMessageRepository;
    private readonly ILiveUpdateService _liveUpdateService;

    public ContactEnquiryService(
        IContactEnquiryRepository contactEnquiryRepository,
        IContactEnquiryFactory contactEnquiryFactory,
        IUserRepository userRepository,
        IEmailFactory emailFactory,
        IEmailMessageRepository emailMessageRepository,
        ILiveUpdateService liveUpdateService)
    {
        _contactEnquiryRepository = contactEnquiryRepository;
        _contactEnquiryFactory = contactEnquiryFactory;
        _userRepository = userRepository;
        _emailFactory = emailFactory;
        _emailMessageRepository = emailMessageRepository;
        _liveUpdateService = liveUpdateService;
    }

    public async Task<PagedResult<ContactEnquiryDto>> ListAsync(ContactEnquiryFilterDto filter, CancellationToken ct) =>
        (await _contactEnquiryRepository.ListAsync(filter, ct)).Convert(enquiry => enquiry.ToDto());

    public async Task SubmitAsync(SubmitContactEnquiryDto dto, CancellationToken ct)
    {
        var enquiry = _contactEnquiryFactory.Create(dto);
        await _contactEnquiryRepository.AddAsync(enquiry, ct);

        // Everyone who can read the enquiries gets it by email.
        var emails = (await _userRepository.ListAsync(ct))
            .Where(user => user.Status == UserStatus.Active && user.Can(AdminPages.Enquiries, AccessAction.Read))
            .Select(user => _emailFactory.EnquiryReceived(enquiry, user.Email))
            .ToList();
        await _emailMessageRepository.AddAsync(emails, ct);
        await _liveUpdateService.NotifyTeamAsync(LiveTopics.Enquiries);
    }

    public async Task FollowUpAsync(int contactEnquiryId, FollowUpContactEnquiryDto dto, CancellationToken ct)
    {
        var enquiry = await _contactEnquiryRepository.GetByIdAsync(contactEnquiryId, ct)
            ?? throw AppException.NotFound("This enquiry no longer exists.");
        _contactEnquiryFactory.Apply(enquiry, dto);
        await _contactEnquiryRepository.UpdateAsync(enquiry, ct);
        await _liveUpdateService.NotifyTeamAsync(LiveTopics.Enquiries);
    }
}
