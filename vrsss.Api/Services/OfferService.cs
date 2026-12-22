using vrsss.Api.Common.Exceptions;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Candidates;
using vrsss.Api.DTOs.Offers;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Interfaces.Repositories;
using vrsss.Api.Interfaces.Services;
using vrsss.Api.Mappings;

namespace vrsss.Api.Services;

public class OfferService : IOfferService
{
    private readonly IOfferRepository _offerRepository;
    private readonly IJobApplicationRepository _jobApplicationRepository;
    private readonly IOfferFactory _offerFactory;
    private readonly IOfferNotifier _offerNotifier;

    public OfferService(
        IOfferRepository offerRepository,
        IJobApplicationRepository jobApplicationRepository,
        IOfferFactory offerFactory,
        IOfferNotifier offerNotifier)
    {
        _offerRepository = offerRepository;
        _jobApplicationRepository = jobApplicationRepository;
        _offerFactory = offerFactory;
        _offerNotifier = offerNotifier;
    }

    public async Task<PagedResult<OfferDto>> ListAsync(OfferFilterDto filter, CancellationToken ct) =>
        (await _offerRepository.ListAsync(filter, ct)).Convert(offer => offer.ToDto());

    public async Task CreateAsync(SaveOfferDto dto, CancellationToken ct)
    {
        var application = await _jobApplicationRepository.GetByIdAsync(dto.JobApplicationId, ct)
            ?? throw AppException.BadRequest("Select a candidate from the list.");
        application.EnsureNotWithdrawn();
        if (dto.Status != OfferStatus.Sent)
        {
            throw AppException.BadRequest("A new offer starts as sent.");
        }
        await EnsureOnlyOneAsync(dto.JobApplicationId, 0, ct);

        var offer = _offerFactory.Create(dto, application);
        await _offerRepository.AddAsync(offer, ct);
        await _offerNotifier.SentAsync(offer, ct);
    }

    public async Task UpdateAsync(int offerId, SaveOfferDto dto, CancellationToken ct)
    {
        var offer = await _offerRepository.GetByIdAsync(offerId, ct) ?? throw NoOffer();
        var oldStatus = offer.Status;
        var oldTerms = (offer.Ctc, offer.JoiningDate, offer.Notes);
        _offerFactory.Apply(offer, dto);
        var termsChanged = oldTerms != (offer.Ctc, offer.JoiningDate, offer.Notes);
        if (termsChanged && oldStatus != OfferStatus.Sent)
        {
            throw AppException.Conflict("The candidate has already answered this offer. Withdraw it and make a new one.");
        }
        if (offer.Status is OfferStatus.Sent or OfferStatus.Accepted)
        {
            offer.JobApplication.EnsureNotWithdrawn();
            await EnsureOnlyOneAsync(offer.JobApplicationId, offerId, ct);
        }
        if (offer.Status != oldStatus)
        {
            offer.RespondedAt = offer.Status is OfferStatus.Accepted or OfferStatus.Declined ? DateTimeOffset.UtcNow : null;
        }
        await _offerRepository.UpdateAsync(offer, ct);

        if (offer.Status == OfferStatus.Sent && (termsChanged || oldStatus != OfferStatus.Sent))
        {
            await _offerNotifier.SentAsync(offer, ct);
        }
        else
        {
            await _offerNotifier.ChangedAsync(offer);
        }
    }

    public async Task RespondAsync(int candidateId, int offerId, RespondToOfferDto dto, CancellationToken ct)
    {
        var offer = await _offerRepository.GetByIdAsync(offerId, ct);
        if (offer is null || offer.JobApplication.CandidateId != candidateId)
        {
            throw NoOffer();
        }
        if (offer.Status != OfferStatus.Sent)
        {
            throw AppException.Conflict("This offer was already answered or taken back.");
        }
        offer.Status = dto.Accept!.Value ? OfferStatus.Accepted : OfferStatus.Declined;
        offer.ResponseNote = dto.Note?.Trim() ?? "";
        offer.RespondedAt = DateTimeOffset.UtcNow;
        await _offerRepository.UpdateAsync(offer, ct);
        await _offerNotifier.AnsweredAsync(offer, ct);
    }

    private async Task EnsureOnlyOneAsync(int jobApplicationId, int exceptOfferId, CancellationToken ct)
    {
        if (await _offerRepository.HasRunningAsync(jobApplicationId, exceptOfferId, ct))
        {
            throw AppException.Conflict("This candidate already has an offer. Withdraw it first.");
        }
    }

    private static AppException NoOffer() => AppException.NotFound("This offer no longer exists.");
}
