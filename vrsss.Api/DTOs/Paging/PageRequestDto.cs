using System.ComponentModel.DataAnnotations;

namespace vrsss.Api.DTOs.Paging;

/// <summary>Which part of a long list to send.</summary>
public class PageRequestDto
{
    [Range(1, 100_000, ErrorMessage = "The page number is not valid.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "A page has 1 to 100 rows.")]
    public int PageSize { get; set; } = 20;

    [MaxLength(100)]
    public string? Search { get; set; }
}
