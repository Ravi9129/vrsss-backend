using System.ComponentModel.DataAnnotations;
using vrsss.Api.DTOs.Paging;

namespace vrsss.Api.DTOs.Jobs;

public class PublicJobFilterDto : PageRequestDto
{
    [MaxLength(150)]
    public string? Department { get; set; }

    [MaxLength(150)]
    public string? CityName { get; set; }

    [MaxLength(50)]
    public string? WorkMode { get; set; }

    [MaxLength(50)]
    public string? Experience { get; set; }
}
