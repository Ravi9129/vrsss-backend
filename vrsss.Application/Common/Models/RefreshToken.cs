namespace vrsss.Application.Common.Models;

/// <summary>The value goes to the browser, the hash to the database.</summary>
public record RefreshToken(string Value, string Hash, DateTimeOffset ExpiresAt);
