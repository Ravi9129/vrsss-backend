using Microsoft.AspNetCore.Mvc;
using vrsss.Api.Common.Constants;
using vrsss.Api.Common.Models;
using vrsss.Api.DTOs.Offers;
using vrsss.Api.Enums;
using vrsss.Api.Filters;
using vrsss.Api.Interfaces.Services;

namespace vrsss.Api.Controllers;

[ApiController]
[Route("api/offers")]
public class OffersController : ControllerBase
{
    private readonly IOfferService _offerService;

    public OffersController(IOfferService offerService)
    {
        _offerService = offerService;
    }

    [HttpGet]
    [RequireAccess(AdminPages.Offers)]
    public async Task<ApiResponse> List([FromQuery] OfferFilterDto filter, CancellationToken ct) =>
        ApiResponse.Ok(await _offerService.ListAsync(filter, ct));

    [HttpPost]
    [RequireAccess(AdminPages.Offers, AccessAction.Write)]
    public async Task<ApiResponse> Create(SaveOfferDto dto, CancellationToken ct)
    {
        await _offerService.CreateAsync(dto, ct);
        return ApiResponse.Ok();
    }

    [HttpPut("{offerId:int}")]
    [RequireAccess(AdminPages.Offers, AccessAction.Write)]
    public async Task<ApiResponse> Update(int offerId, SaveOfferDto dto, CancellationToken ct)
    {
        await _offerService.UpdateAsync(offerId, dto, ct);
        return ApiResponse.Ok();
    }
}
