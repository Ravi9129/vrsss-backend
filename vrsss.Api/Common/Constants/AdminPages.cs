namespace vrsss.Api.Common.Constants;

/// <summary>Page names shared with the admin website.</summary>
public static class AdminPages
{
    public const string Jobs = "jobs";
    public const string Lookups = "lookups";
    public const string Candidates = "candidates";
    public const string Enquiries = "enquiries";
    public const string Clients = "clients";
    public const string Interviews = "interviews";
    public const string Offers = "offers";
    public const string Reports = "reports";

    /// <summary>Not a page: every signed-in team member passes. For dropdowns and a member's own work.</summary>
    public const string Any = "*";

    public static readonly string[] All = [Jobs, Lookups, Candidates, Enquiries, Clients, Interviews, Offers, Reports];
}
