using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using vrsss.Api.Tests.Support;

namespace vrsss.Api.Tests;

public class PasswordResetTests(ApiFactory api) : ApiTest(api)
{
    private const string NewPassword = "Another-password-2";

    [Fact]
    public async Task The_link_changes_the_password_once_and_ends_open_sessions()
    {
        var (oldSession, user) = await TeamAsync();
        var token = await RequestTokenAsync(user.Email);

        await OkAsync(await ResetAsync(token));

        await SignInAsync(user.Email, NewPassword);
        await RefusedAsync(HttpStatusCode.Unauthorized, await oldSession.GetAsync("/api/dashboard"));
        await RefusedAsync(HttpStatusCode.BadRequest, await ResetAsync(token), "already used");
    }

    [Fact]
    public async Task A_candidate_can_reset_too_and_a_new_link_replaces_the_old_one()
    {
        var (_, email) = await CandidateAsync();
        var first = await RequestTokenAsync(email);
        var second = await RequestTokenAsync(email);

        await RefusedAsync(HttpStatusCode.BadRequest, await ResetAsync(first));
        await OkAsync(await ResetAsync(second));
        await SignInAsync(email, NewPassword);
    }

    [Fact]
    public async Task An_unknown_email_gets_the_same_answer_and_no_email()
    {
        var email = NewEmail();
        await OkAsync(await Api.CreateClient().PostAsJsonAsync("/api/auth/forgot-password", new { email }));
        await Api.SendEmailsAsync();
        Assert.DoesNotContain(Api.EmailSender.Sent, sent => sent.ToEmail == email);
    }

    private async Task<string> RequestTokenAsync(string email)
    {
        await OkAsync(await Api.CreateClient().PostAsJsonAsync("/api/auth/forgot-password", new { email }));
        await Api.SendEmailsAsync();
        var body = Api.EmailSender.Sent.Last(sent => sent.ToEmail == email && sent.Subject.Contains("password")).Body;
        return Regex.Match(body, @"token=([\w-]+)").Groups[1].Value;
    }

    private Task<HttpResponseMessage> ResetAsync(string token) =>
        Api.CreateClient().PostAsJsonAsync("/api/auth/reset-password", new { token, newPassword = NewPassword });
}
