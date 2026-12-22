namespace vrsss.Api.Common.Models;

/// <summary>The team and the candidates are in India, so days and the times in emails are Indian. India has no summer time.</summary>
public static class IndiaTime
{
    private static readonly TimeSpan Offset = new(5, 30, 0);

    public static DateOnly Today() => DateOnly.FromDateTime(DateTimeOffset.UtcNow.ToOffset(Offset).DateTime);

    /// <summary>The moment an Indian day starts, in UTC as the database stores it.</summary>
    public static DateTimeOffset StartOf(DateOnly day) => new DateTimeOffset(day.ToDateTime(TimeOnly.MinValue), Offset).ToUniversalTime();

    public static string Format(DateTimeOffset time) =>
        time.ToOffset(Offset).ToString("ddd, d MMM yyyy 'at' h:mm tt", System.Globalization.CultureInfo.InvariantCulture) + " (India time)";
}
