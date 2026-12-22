using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using vrsss.Api.Common.Models;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Security;

namespace vrsss.Api.Factories;

public class ActivityLogFactory : IActivityLogFactory
{
    private const int MaxValueLength = 80;
    private const int MaxTitleLength = 200;

    /// <summary>Changes that follow from another change, or that only the server uses.</summary>
    private static readonly HashSet<string> HiddenProperties =
    [
        nameof(JobApplication.StatusUpdatedAt), nameof(Interview.MeetingCode), nameof(Job.AlertsSentAt),
        nameof(InterviewScorecard.UpdatedAt), nameof(User.FailedLogins), nameof(User.LockedUntil),
        nameof(User.LastLoginAt), nameof(User.MustChangePassword)
    ];

    public ActivityLog? Create(EntityEntry entry, CurrentUser currentUser)
    {
        if (Describe(entry.Entity) is not { } record || FindAction(entry) is not { } action)
        {
            return null;
        }
        var details = action == ActivityAction.Changed ? DescribeChanges(entry) : "";
        if (action == ActivityAction.Changed && details.Length == 0)
        {
            return null;
        }
        return new ActivityLog
        {
            UserId = currentUser.UserId,
            UserName = currentUser.FullName,
            Action = action,
            Subject = record.Subject,
            Title = Shorten(record.Title, MaxTitleLength),
            Details = Shorten(details, ActivityLog.MaxDetailsLength)
        };
    }

    private static (string Subject, string Title)? Describe(object entity) => entity switch
    {
        Job job => ("Job", job.Title),
        Client client => ("Client", client.Name),
        City city => ("City", city.Name),
        JobMaster item => ("Job master", item.Name),
        JobApplication application => ("Application", application.FullName),
        ApplicationNote note => ("Note", note.Text),
        Interview interview => ("Interview", $"{interview.Round} with {interview.Interviewer}"),
        InterviewScorecard scorecard => ("Scorecard", $"{scorecard.Recommendation} by {scorecard.ReviewerName}"),
        Offer offer => ("Offer", $"{offer.Ctc}, joining {offer.JoiningDate:d MMM yyyy}"),
        ContactEnquiry enquiry => ("Enquiry", enquiry.FullName),
        User user => ("Team member", user.FullName),
        _ => null
    };

    private static ActivityAction? FindAction(EntityEntry entry) => entry.State switch
    {
        EntityState.Added => ActivityAction.Created,
        EntityState.Deleted => ActivityAction.Deleted,
        // Jobs and clients are hidden instead of deleted.
        EntityState.Modified when entry.Entity is Job { IsActive: false } or Client { IsActive: false } => ActivityAction.Deleted,
        EntityState.Modified => ActivityAction.Changed,
        // New page access lies in its own rows, so the user itself can look unchanged.
        EntityState.Unchanged when entry.Entity is User user && AccessChanged(entry, user) => ActivityAction.Changed,
        _ => null
    };

    private static string DescribeChanges(EntityEntry entry)
    {
        var changes = entry.Properties
            .Where(property => property.IsModified && !HiddenProperties.Contains(property.Metadata.Name)
                && !Equals(property.OriginalValue, property.CurrentValue))
            .Select(DescribeChange)
            .ToList();
        if (entry.Entity is User user && AccessChanged(entry, user))
        {
            changes.Add("Page access saved");
        }
        return string.Join("; ", changes);
    }

    private static string DescribeChange(PropertyEntry property)
    {
        var name = property.Metadata.Name;
        // The log is no place for a password, and the number of a city or client says nothing.
        return name == nameof(User.Password) || property.Metadata.IsForeignKey()
            ? $"{(name.EndsWith("Id") ? name[..^2] : name)} changed"
            : $"{name}: {ToText(property.OriginalValue)} → {ToText(property.CurrentValue)}";
    }

    private static bool AccessChanged(EntityEntry entry, User user) =>
        user.PageAccess.Any(access => entry.Context.Entry(access).State != EntityState.Unchanged);

    private static string ToText(object? value) => value switch
    {
        null or "" => "(empty)",
        DateTimeOffset time => IndiaTime.Format(time),
        _ => Shorten(value.ToString() ?? "", MaxValueLength)
    };

    private static string Shorten(string text, int length) => text.Length <= length ? text : $"{text[..(length - 1)]}…";
}
