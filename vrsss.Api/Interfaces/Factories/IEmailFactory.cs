using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

/// <summary>Writes the emails. Who gets one, and when, is decided by the notifiers.</summary>
public interface IEmailFactory
{
    EmailMessage ApplicationReceived(JobApplication application, string jobTitle);
    EmailMessage StatusChanged(JobApplication application, string jobTitle);
    EmailMessage InterviewScheduled(Interview interview, JobApplication application, string jobTitle, bool isChange);
    EmailMessage InterviewCancelled(Interview interview, JobApplication application, string jobTitle);
    EmailMessage InterviewAnswered(Interview interview, string toEmail);
    EmailMessage OfferSent(Offer offer);
    EmailMessage OfferAnswered(Offer offer, string toEmail);
    EmailMessage EnquiryReceived(ContactEnquiry enquiry, string toEmail);
    EmailMessage PasswordReset(string toEmail, string fullName, string token);
    EmailMessage NewJob(Job job, Candidate candidate);
}
