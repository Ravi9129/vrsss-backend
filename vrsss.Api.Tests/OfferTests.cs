using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using vrsss.Api.Entities;
using vrsss.Api.Enums;
using vrsss.Api.Tests.Support;

namespace vrsss.Api.Tests;

public class OfferTests(ApiFactory api) : ApiTest(api)
{
    [Fact]
    public async Task A_candidate_answers_an_offer_once_and_the_terms_then_stay()
    {
        var (admin, user) = await TeamAsync();
        var (candidate, email) = await CandidateAsync();
        var (stranger, _) = await CandidateAsync();
        var applicationId = await ApplyAsync(candidate, await JobAsync(job => job.RecruiterId = user.UserId), email);
        await OkAsync(await admin.PostAsJsonAsync("/api/offers", Body(applicationId, "12 LPA")));
        await RefusedAsync(HttpStatusCode.Conflict, await admin.PostAsJsonAsync("/api/offers", Body(applicationId, "13 LPA")), "already has an offer");
        var offerId = (await FindAsync(applicationId)).OfferId;
        var path = $"/api/candidates/me/offers/{offerId}/response";

        await RefusedAsync(HttpStatusCode.NotFound, await stranger.PutAsJsonAsync(path, new { accept = true }));
        await RefusedAsync(HttpStatusCode.BadRequest, await candidate.PutAsJsonAsync(path, new { }));
        await OkAsync(await candidate.PutAsJsonAsync(path, new { accept = true, note = "Thank you" }));
        await RefusedAsync(HttpStatusCode.Conflict, await candidate.PutAsJsonAsync(path, new { accept = false }));
        await RefusedAsync(HttpStatusCode.Conflict, await admin.PutAsJsonAsync($"/api/offers/{offerId}", Body(applicationId, "10 LPA", "Accepted")));
        Assert.Equal((OfferStatus.Accepted, "12 LPA"), ((await FindAsync(applicationId)).Status, (await FindAsync(applicationId)).Ctc));

        await Api.SendEmailsAsync();
        Assert.Contains(Api.EmailSender.Sent, sent => sent.ToEmail == email && sent.Subject.StartsWith("Job offer"));
        Assert.Contains(Api.EmailSender.Sent, sent => sent.ToEmail == user.Email && sent.Subject.Contains("accepted the offer"));
    }

    [Fact]
    public async Task Taking_an_application_back_ends_its_offer_and_interviews()
    {
        var (admin, _) = await TeamAsync();
        var (candidate, email) = await CandidateAsync();
        var applicationId = await ApplyAsync(candidate, await JobAsync(), email);
        await OkAsync(await admin.PostAsJsonAsync("/api/offers", Body(applicationId, "12 LPA")));
        await Api.WithDbAsync(db =>
        {
            db.Interviews.Add(new Interview { JobApplicationId = applicationId, ScheduledAt = DateTimeOffset.UtcNow.AddDays(1), DurationMinutes = 30 });
            return db.SaveChangesAsync();
        });

        await OkAsync(await candidate.PostAsync($"/api/candidates/me/applications/{applicationId}/withdraw", null));

        Assert.Equal(OfferStatus.Withdrawn, (await FindAsync(applicationId)).Status);
        Assert.Equal(InterviewStatus.Cancelled,
            await Api.QueryAsync(db => db.Interviews.Where(item => item.JobApplicationId == applicationId).Select(item => item.Status).SingleAsync()));
    }

    private static object Body(int applicationId, string ctc, string status = "Sent") =>
        new { jobApplicationId = applicationId, ctc, joiningDate = "2027-02-01", status };

    private Task<Offer> FindAsync(int applicationId) =>
        Api.QueryAsync(db => db.Offers.AsNoTracking().SingleAsync(item => item.JobApplicationId == applicationId));
}
