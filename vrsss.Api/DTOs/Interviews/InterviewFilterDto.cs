using vrsss.Api.DTOs.Paging;
using vrsss.Api.Enums;

namespace vrsss.Api.DTOs.Interviews;

public class InterviewFilterDto : PageRequestDto
{
    public InterviewView View { get; set; }
}
