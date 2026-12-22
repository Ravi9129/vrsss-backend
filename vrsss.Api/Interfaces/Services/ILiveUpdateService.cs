namespace vrsss.Api.Interfaces.Services;

/// <summary>Tells open pages that something changed, so nobody has to reload.</summary>
public interface ILiveUpdateService
{
    Task NotifyTeamAsync(string topic);

    /// <param name="candidateId">Nothing happens for an applicant without an account.</param>
    Task NotifyCandidateAsync(int? candidateId, string topic);
}
