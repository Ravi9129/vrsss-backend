using vrsss.Api.DTOs.Paging;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Offers;

public class OfferFilterDto : PageRequestDto
{
    public OfferStatus? Status { get; set; }
}
