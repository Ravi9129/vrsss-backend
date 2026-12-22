namespace vrsss.Api.Common.Models;

/// <summary>One page of a list, with the number of rows in all pages.</summary>
public record PagedResult<T>(List<T> Items, int Total, int Page, int PageSize)
{
    public PagedResult<TResult> Convert<TResult>(Converter<T, TResult> convert) => new(Items.ConvertAll(convert), Total, Page, PageSize);
}
