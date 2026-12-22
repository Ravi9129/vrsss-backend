using vrsss.Api.Common.Constants;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Services;

public class OfferNotifier : IOfferNotifier
{
    private readonly IEmailFactory _emailFactory;
    private readonly IEmailMessageRepository _emailMessageRepository;
    private readonly IRecruiterService _recruiterService;
    private readonly ILiveUpdateService _liveUpdateService;

    public OfferNotifier(
        IEmailFactory emailFactory,
        IEmailMessageRepository emailMessageRepository,
        IRecruiterService recruiterService,
        ILiveUpdateService liveUpdateService)
    {
        _emailFactory = emailFactory;
        _emailMessageRepository = emailMessageRepository;
        _recruiterService = recruiterService;
        _liveUpdateService = liveUpdateService;
    }

    public async Task SentAsync(Offer offer, CancellationToken ct)
    {
        await _emailMessageRepository.AddAsync([_emailFactory.OfferSent(offer)], ct);
        await ChangedAsync(offer);
    }

    public async Task ChangedAsync(Offer offer)
    {
        await _liveUpdateService.NotifyTeamAsync(LiveTopics.Offers);
        await _liveUpdateService.NotifyCandidateAsync(offer.JobApplication.CandidateId, LiveTopics.Offers);
    }

    public async Task AnsweredAsync(Offer offer, CancellationToken ct)
    {
        if (await _recruiterService.FindEmailAsync(offer.JobApplication, ct) is { } email)
        {
            await _emailMessageRepository.AddAsync([_emailFactory.OfferAnswered(offer, email)], ct);
        }
        await ChangedAsync(offer);
    }
}
