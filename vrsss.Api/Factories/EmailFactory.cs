using vrsss.Api.Common.Models;
using vrsss.Api.Common.Settings;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Interfaces.Factories;
using vrsss.Api.Mappings;

namespace vrsss.Api.Factories;

public class EmailFactory : IEmailFactory
{
    private readonly WebsiteSettings _website;

    public EmailFactory(WebsiteSettings website)
    {
        _website = website;
    }

    public EmailMessage ApplicationReceived(JobApplication application, string jobTitle) => Create(
        application.Email, $"We received your application: {jobTitle}", application.FullName,
        $"Thank you for applying for {jobTitle}. Our team will read your resume and contact you.",
        FollowLine(application));

    public EmailMessage StatusChanged(JobApplication application, string jobTitle) => Create(
        application.Email, $"Your application for {jobTitle}: {application.StatusName}", application.FullName,
        $"The status of your application for {jobTitle} is now: {application.StatusName}.",
        FollowLine(application));

    public EmailMessage InterviewScheduled(Interview interview, JobApplication application, string jobTitle, bool isChange) => Create(
        application.Email,
        $"{(isChange ? "Interview changed" : "Interview scheduled")}: {interview.Round} for {jobTitle}",
        application.FullName,
        isChange ? "Your interview has new details:" : "We would like to talk to you:",
        $"""
        Job: {jobTitle}
        Round: {interview.Round}
        Time: {IndiaTime.Format(interview.ScheduledAt)}
        Length: {interview.DurationMinutes} minutes
        How: {interview.Mode}
        """,
        WhereLine(interview),
        application.CandidateId is null ? "" : $"Confirm it or ask for another time: {_website.LinkTo("/my-applications")}");

    public EmailMessage InterviewCancelled(Interview interview, JobApplication application, string jobTitle) => Create(
        application.Email, $"Interview cancelled: {interview.Round} for {jobTitle}", application.FullName,
        $"The interview \"{interview.Round}\" for {jobTitle} on {IndiaTime.Format(interview.ScheduledAt)} is cancelled. We will contact you about the next step.");

    public EmailMessage InterviewAnswered(Interview interview, string toEmail)
    {
        var name = interview.JobApplication.FullName;
        var isConfirmed = interview.CandidateResponse == InterviewResponse.Confirmed;
        return Create(
            toEmail, isConfirmed ? $"{name} confirmed the interview" : $"{name} asks for another interview time", "",
            $"{interview.Round} on {IndiaTime.Format(interview.ScheduledAt)}",
            isConfirmed || interview.RequestedTime is not { } time ? "" : $"Requested time: {IndiaTime.Format(time)}",
            interview.ResponseNote.Length == 0 ? "" : $"Note: {interview.ResponseNote}",
            $"Open the interviews: {_website.LinkTo("/admin/interviews")}");
    }

    public EmailMessage OfferSent(Offer offer)
    {
        var application = offer.JobApplication;
        var jobTitle = TitleOf(application);
        return Create(
            application.Email, $"Job offer: {jobTitle}", application.FullName,
            $"Congratulations! We would like to offer you the position {jobTitle}.",
            $"""
            CTC: {offer.Ctc}
            Joining date: {offer.JoiningDate.ToString("d MMMM yyyy", System.Globalization.CultureInfo.InvariantCulture)}
            """,
            offer.Notes,
            application.CandidateId is null
                ? "Reply to this email or call us to accept the offer."
                : $"Accept or decline the offer: {_website.LinkTo("/my-applications")}");
    }

    public EmailMessage OfferAnswered(Offer offer, string toEmail)
    {
        var name = offer.JobApplication.FullName;
        return Create(
            toEmail, $"{name} {(offer.Status == OfferStatus.Accepted ? "accepted" : "declined")} the offer", "",
            $"{TitleOf(offer.JobApplication)}, {offer.Ctc}",
            offer.ResponseNote.Length == 0 ? "" : $"Note: {offer.ResponseNote}",
            $"Open the offers: {_website.LinkTo("/admin/offers")}");
    }

    public EmailMessage EnquiryReceived(ContactEnquiry enquiry, string toEmail) => Create(
        toEmail, $"New enquiry from {enquiry.FullName}", "",
        $"""
        Company: {enquiry.Company}
        Service: {enquiry.ServiceName}
        Email: {enquiry.Email}
        Phone: {enquiry.Phone}
        """,
        enquiry.Message,
        $"Follow up: {_website.LinkTo("/admin/enquiries")}");

    public EmailMessage PasswordReset(string toEmail, string fullName, string token) => Create(
        toEmail, "Choose a new password", fullName,
        $"Open this link within {Entities.PasswordReset.ValidFor.TotalMinutes:0} minutes to choose a new password:",
        _website.LinkTo($"/reset-password?token={token}"),
        "If you did not ask for this, ignore this email. Your password stays as it is.");

    public EmailMessage NewJob(Job job, Candidate candidate) => Create(
        candidate.Email, $"New job for you: {job.Title}", candidate.FullName,
        $"A new job matches your skills: {job.Title}.",
        $"Skills: {job.Skills}",
        $"Read more and apply: {_website.LinkTo($"/apply-job?jobId={job.JobId}")}",
        $"You can switch these emails off on your profile: {_website.LinkTo("/my-profile")}");

    private string FollowLine(JobApplication application) =>
        application.CandidateId is null ? "" : $"Follow your application: {_website.LinkTo("/my-applications")}";

    private string WhereLine(Interview interview)
    {
        if (interview.ToMeetingPath() is { Length: > 0 } path)
        {
            return $"Join in your browser, from {MeetingSettings.OpensBefore.TotalMinutes:0} minutes before the start: {_website.LinkTo(path)}";
        }
        return interview.MeetingDetails.Length == 0 ? "" : $"Where: {interview.MeetingDetails}";
    }

    private static string TitleOf(JobApplication application) => application.Job?.Title ?? application.RoleTitle;

    /// <summary>Empty parts are left out. Names come from visitors, so a line break in one never reaches the subject.</summary>
    private static EmailMessage Create(string toEmail, string subject, string name, params string[] parts)
    {
        var greeting = name.Length == 0 ? "Hello," : $"Dear {name},";
        var text = parts.Select(part => part.ReplaceLineEndings("\n").Trim()).Where(part => part.Length > 0);
        return new EmailMessage
        {
            ToEmail = toEmail,
            Subject = subject.ReplaceLineEndings(" ") is { Length: > 300 } longSubject ? longSubject[..300] : subject.ReplaceLineEndings(" "),
            Body = string.Join("\n\n", [greeting, .. text, "VR Staffing Solutions Services"])
        };
    }
}
