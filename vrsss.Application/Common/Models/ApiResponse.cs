namespace vrsss.Application.Common.Models;

/// <summary>Every endpoint answers in this shape.</summary>
public record ApiResponse(bool IsSuccess, string Message, object? DataObj)
{
    public static ApiResponse Ok(object? data = null) => new(true, "", data);
    public static ApiResponse Fail(string message) => new(false, message, null);
}
