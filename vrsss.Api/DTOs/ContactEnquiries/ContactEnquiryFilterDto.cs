using vrsss.Api.DTOs.Paging;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.ContactEnquiries;

public class ContactEnquiryFilterDto : PageRequestDto
{
    public EnquiryStatus? Status { get; set; }
}
