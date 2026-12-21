using vrsss.Domain.Enums;

namespace vrsss.Domain.Entities;

/// <summary>What a member may do on one admin page.</summary>
public class PageAccess
{
    public string Page { get; set; } = "";
    public bool Read { get; set; }
    public bool Write { get; set; }
    public bool Delete { get; set; }

    public bool Allows(AccessAction action) => action switch
    {
        AccessAction.Read => Read,
        AccessAction.Write => Write,
        AccessAction.Delete => Delete,
        _ => false
    };
}

/// <summary>Page names shared with the admin website.</summary>
public static class AdminPages
{
    public const string Jobs = "jobs";
    public const string Lookups = "lookups";
    public const string Candidates = "candidates";
    public const string Enquiries = "enquiries";

    public static readonly string[] All = [Jobs, Lookups, Candidates, Enquiries];
}
