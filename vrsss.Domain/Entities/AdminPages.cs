namespace vrsss.Domain.Entities;

/// <summary>Page names shared with the admin website.</summary>
public static class AdminPages
{
    public const string Jobs = "jobs";
    public const string Lookups = "lookups";
    public const string Candidates = "candidates";
    public const string Enquiries = "enquiries";

    public static readonly string[] All = [Jobs, Lookups, Candidates, Enquiries];
}
