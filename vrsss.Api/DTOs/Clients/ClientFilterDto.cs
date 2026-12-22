using vrsss.Api.DTOs.Paging;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Clients;

public class ClientFilterDto : PageRequestDto
{
    public ClientStatus? Status { get; set; }
}
